using BHW.Common.DTO.TrainingDTO;
using BHW.Data.Infrastructure.Entities;
using Newtonsoft.Json;
using VimeoDotNet;
using VimeoDotNet.Models;

namespace BHW.Server.Utility
{
    public class VimeoServices
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly VimeoClient _vimeoClient;
        public VimeoServices(IConfiguration config)
        {
            _config = config;
            string baseUrl = _config.GetSection("Vimeo:BaseUrl").Value;
            string token = _config.GetSection("Vimeo:Token").Value;
            _vimeoClient = new VimeoClient(token);
            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(baseUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        private async Task<string> GetUploadUrlAsync()
        {
            string apiUrl = "/me/videos";
            HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, null);
            response.EnsureSuccessStatusCode();

            string responseContent = await response.Content.ReadAsStringAsync();
            dynamic responseData = JsonConvert.DeserializeObject(responseContent);
            string uploadUrl = responseData.upload.upload_link;

            return uploadUrl;
        }
        public async Task<VideoDTO> GetVideoInformationAsync(long videoId)
        {
            VideoDTO video = null;
            string url = $"/videos/{videoId}";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            string responseContent = await response.Content.ReadAsStringAsync();
            dynamic videoData = Newtonsoft.Json.JsonConvert.DeserializeObject(responseContent);
            if (response.StatusCode != System.Net.HttpStatusCode.NotFound)
            {
                string vimeoId = videoData.uri;
                int duration = videoData.duration;
                int minutes = duration / 60;
                int remainingSeconds = duration % 60;
                string formattedTime = string.Format("{0:00}:{1:00}", minutes, remainingSeconds);
                video = new VideoDTO()
                {
                    VimeoId = vimeoId.Split('/').LastOrDefault(),
                    VideoTitle = videoData.name,
                    VideoDescription = videoData.description,
                    VideoLink = videoData.player_embed_url,
                    TimeDuration = formattedTime,
                };
            }
            return video?? new VideoDTO();
        }
        public async Task<string> UploadVideoAsync(byte[] videoBytes, string videoFileName, byte[] thumbnailBytes, string thumbnailFileName, string title, string description)
        {
            string uploadUrl = await GetUploadUrlAsync();

            var content = new MultipartFormDataContent();
            var videoContent = new ByteArrayContent(videoBytes);
            var thumbnailContent = new ByteArrayContent(thumbnailBytes);
            content.Add(thumbnailContent, "thumbnail", thumbnailFileName);
            content.Add(videoContent, "file", videoFileName);
            content.Add(new StringContent(title), "name");
            content.Add(new StringContent(description), "description");

            HttpResponseMessage response = await _httpClient.PostAsync(uploadUrl, content);
            response.EnsureSuccessStatusCode();

            string responseContent = await response.Content.ReadAsStringAsync();
            dynamic responseData = JsonConvert.DeserializeObject(responseContent);
            string videoUri = responseData.link;

            return videoUri;
        }
        public async Task<List<VideoDTO>> GetVideoListAsync()
        {
            string apiUrl = "/me/videos";
            HttpResponseMessage response = await _httpClient.GetAsync(apiUrl);
            response.EnsureSuccessStatusCode();

            string responseContent = await response.Content.ReadAsStringAsync();
            dynamic responseData = Newtonsoft.Json.JsonConvert.DeserializeObject(responseContent);
            var videoList = new List<VideoDTO>();

            foreach (var videoData in responseData.data)
            {
                string vimeoId = videoData.uri;
                int duration = videoData.duration;
                int minutes = duration / 60;
                int remainingSeconds = duration % 60; 
                string formattedTime = string.Format("{0:00}:{1:00}", minutes, remainingSeconds);
                var video = new VideoDTO()
                {
                    VimeoId = vimeoId.Split('/').LastOrDefault(),
                    VideoTitle = videoData.name,
                    VideoDescription = videoData.description,
                    VideoLink = videoData.player_embed_url,
                    TimeDuration = formattedTime,
                };
                videoList.Add(video);
            }

            return videoList;
        }
        public async Task<VimeoDotNet.Models.Video> GetVideoWatchedTimeById(long id)
        {
           var video = await _vimeoClient.GetVideoAsync(id);
            return video;
        }
    }
}

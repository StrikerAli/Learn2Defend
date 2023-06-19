using BHW.Common.DTO.FileDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BHW.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IUnitOfWork _unitOfWork;

        public FileController(IWebHostEnvironment env, IUnitOfWork unitOfWork)
        {
            _env = env;
            _unitOfWork = unitOfWork;
        }

        //[HttpGet("{fileName}")]
        //public async Task<IActionResult> DownloadFile(string fileName)
        //{
        //    var uploadResult = await _unitOfWork.QuizQuestionImages.FirstOrDefaultAsync(u => u.StoredFileName.Equals(fileName));

        //    var path = Path.Combine(_env.ContentRootPath, "uploads", fileName);

        //    var memory = new MemoryStream();
        //    using (var stream = new FileStream(path, FileMode.Open))
        //    {
        //        await stream.CopyToAsync(memory);
        //    }
        //    memory.Position = 0;
        //    return File(memory, uploadResult.ContentType, Path.GetFileName(path));
        //}

        [HttpPost]
        public async Task<ActionResult<UploadResult>> UploadFile(IFormFile file)
        {
            var uploadResult = new UploadResult();
            string trustedFileNameForFileStorage;
            var untrustedFileName = file.FileName;
            uploadResult.FileName = untrustedFileName;

            trustedFileNameForFileStorage = Path.GetRandomFileName();

            var path = Path.Combine("C:\\images\\", trustedFileNameForFileStorage);
            await using FileStream fs = new(path, FileMode.Create);
            await file.CopyToAsync(fs);

            uploadResult.StoredFileName = trustedFileNameForFileStorage;
            uploadResult.ContentType = file.ContentType;

            QuizQuestionImages quizQuestionImages = new QuizQuestionImages()
            {
                ContentType = uploadResult.ContentType,
                FileName = uploadResult.FileName,
                StoredFileName = uploadResult.StoredFileName,
                IsActive = true
            };

            var response = await _unitOfWork.QuizQuestionImagesRepository.Add(quizQuestionImages);
            if (response.Success)
            {
                uploadResult.Id = response.Data.Id;
            }

            return Ok(uploadResult);
        }
        [HttpPost("UploadImage")]
        public async Task<ActionResult<string>> UploadImage(IFormFile file)
        {
            var uploadResult = new UploadResult();
            string fileUrl = string.Empty;
            string trustedFileNameForFileStorage;
            var untrustedFileName = file.FileName;
            uploadResult.FileName = untrustedFileName;

            trustedFileNameForFileStorage = Path.GetRandomFileName();

            var path = Path.Combine("C:\\images\\", trustedFileNameForFileStorage);
            
            await using FileStream fs = new(path, FileMode.Create);
            await file.CopyToAsync(fs);

            uploadResult.StoredFileName = trustedFileNameForFileStorage;
            uploadResult.ContentType = file.ContentType;

            QuizQuestionImages quizQuestionImages = new QuizQuestionImages()
            {
                ContentType = uploadResult.ContentType,
                FileName = uploadResult.FileName,
                StoredFileName = uploadResult.StoredFileName,
                IsActive = true
            };

            var response = await _unitOfWork.QuizQuestionImagesRepository.Add(quizQuestionImages);
            if (response.Success)
            {
                uploadResult.Id = response.Data.Id;
                fileUrl = Path.Combine("C:\\images\\", uploadResult.FileName);
            }

            return Ok(fileUrl);
        }
        string ChangeFileExtension(ReadOnlySpan<char> path, ReadOnlySpan<char> extension)
        {
            var lastPeriod = path.LastIndexOf('.');
            return string.Concat(path[..lastPeriod], extension);
        }
        [HttpGet("GetImageById")]
        public async Task<ServiceResponse<string>> ReadFileById(int id)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            var file = _unitOfWork.QuizQuestionImagesRepository.GetById(id);
            if (file != null || file.StoredFileName != null)
            {
                var path = Path.Combine("C:\\images\\", file.StoredFileName);
                var bytes = System.IO.File.ReadAllBytes(path);
                response.Data = Convert.ToBase64String(bytes);
                response.Success = true;
            }
            else
            {
                response.Success = false; 
            }
            return response;
        }

    }
}   
    

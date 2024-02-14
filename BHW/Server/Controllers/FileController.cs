using BHW.Common.DTO.FileDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Text.RegularExpressions;
using APIURLs = BHW.QueryResource.APIUrls.APIUrls;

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
        public async Task<ActionResult> UploadImage(IFormFile file)
        {
            var uploadResult = new UploadResult();
            string fileUrl = string.Empty;
            string trustedFileNameForFileStorage;
            var untrustedFileName = file.FileName;
            uploadResult.FileName = untrustedFileName;

            trustedFileNameForFileStorage = Path.GetRandomFileName();

            var path = Path.Combine("C:\\UploadIcons\\", trustedFileNameForFileStorage);
            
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
            var file = await _unitOfWork.QuizQuestionImagesRepository.GetById(id);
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


        [HttpPost("UploadImageBase64")]
        public async Task<ActionResult> UploadImageBase64()
        {
            var imageFile = Request.Form.Files[0]; 
            string imagePath = string.Empty;
            try
            {
                imagePath = Path.Combine("emailImages", imageFile.FileName);
                var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath);

                using (var fileStream = new FileStream(absolutePath.Replace("Server","Client"), FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Failed to upload image.");
            }

            var baseUrl = $"{APIURLs.BaseUrl}emailImages";
            string imageUrl = $"{baseUrl}/{imageFile.FileName}"; 

            return Ok(new {Url = imageUrl });
        }
        //Upload Categories in database
        [HttpPost("UploadCategories")]
        public async Task<ActionResult> UploadCategories()
        {
            string filePath = @"E:\ProjectFiles\Learn2Defend\categories.xlsx";
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
                    {
                        var sheet = package.Workbook.Worksheets[0];
                        foreach (var row in sheet.Cells["A:A"].Skip(1))
                        {
                            PhishingCategory category = new()
                            {
                                Title = RemoveNumbers(row.Value.ToString()),
                            };
                            await _unitOfWork.PhishingCategoryRepository.Add(category);
                        }
                        foreach (var row in sheet.Cells["B:B"].Skip(1))
                        {
                            NotificationType type = new()
                            {
                                Name = RemoveNumbers(row.Value.ToString()),
                            };
                            await _unitOfWork.NotifyTypeRepository.Add(type);
                        }
                    }
               
            }
            catch (Exception)
            {

                throw;
            }
          
                return Ok();
        }
        static string RemoveNumbers(string input)
        {
            // Use regular expression to replace all numeric characters with an empty string
            return Regex.Replace(input, @"\d", "");
        }
    }
}   
    

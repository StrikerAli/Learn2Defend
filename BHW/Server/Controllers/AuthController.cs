using Azure;
using BHW.Common.DTO.AuthDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace BHW.Server.Controllers
{
    
    [Route("api/[controller]/SystemUsers")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public AuthController(IUnitOfWork unitOfWork, ILogger<AuthController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<ServiceResponse<int>>> Register(RegisterDTO request)
        {
            var response = await _unitOfWork.AuthRepository.Register(
                new SystemUsers
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    Phone = request.Phone,
                    FullName = request.FullName,

                },
                request.Password);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        [HttpPost("Add")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<SystemUsers>>> AddSystemUser(RegisterDTO request)
        {
            var response = await _unitOfWork.AuthRepository.AddSystemUser(request);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> Login(LoginDTO request)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();
            if (request.UserEmail != null && request.Password != null)
            {
               response = await _unitOfWork.AuthRepository.Login(request);
            }
            return Ok(response);
        }

        [HttpPost("CheckEmail")]
        [AllowAnonymous]
        public async Task<ActionResult<ServiceResponse<string>>> CheckEmail([FromBody] string email)
        {
            ServiceResponse<string> response = new ServiceResponse<string>();

            if (!string.IsNullOrWhiteSpace(email))
            {
                bool userExists = await _unitOfWork.AuthRepository.UserExists(email);

                if (userExists)
                {
                    response.Success = true;
                    response.Message = "Email exists.";
                }
                else
                {
                    response.Success = false;
                    response.Message = "Email does not exist.";
                }
            }
            else
            {
                response.Success = false;
                response.Message = "Email is required.";
            }

            return Ok(response);
        }

        [HttpGet("All")]
        public async Task<ServiceResponse<List<SystemUsers>>> GetysteUsers()
        {
            var response =await _unitOfWork.AuthRepository.GetAll();
            if (response.ToList().Count != 0)
            {
                return new ServiceResponse<List<SystemUsers>>
                {
                    Data = response.ToList(),
                    Message = "User Fetched Successfully!"
                };
            }
            return new ServiceResponse<List<SystemUsers>>
            {
                Data = response.ToList(),
                Message = "User Not Found!",
                Success = false
            };

        }
        [HttpPut("UpdateUser"), Authorize]
        public async Task<ServiceResponse<SystemUsers>> UpdateSysteUser(UpdateSystemUserDTO request)
        {
            SystemUsers getExistingSystemUser;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                getExistingSystemUser =await _unitOfWork.AuthRepository.GetById(Convert.ToInt64(userId.ToString()));
                getExistingSystemUser.FullName = request.FullName ?? getExistingSystemUser.FullName;
                getExistingSystemUser.Phone = request.Phone ?? getExistingSystemUser.Phone;
                getExistingSystemUser.Email = request.Email ?? getExistingSystemUser.Email;
                getExistingSystemUser.UserName = !request.UserName.IsNullOrEmpty() ? request.UserName : getExistingSystemUser.UserName;
                var response = await _unitOfWork.AuthRepository.Update(getExistingSystemUser);
                return response;
            }
            else
            {
                return new ServiceResponse<SystemUsers>
                {
                    Message = "User Not Updated!"

                };
            }
        }
        [HttpPut("{Id}"), Authorize]
        public async Task<ServiceResponse<SystemUsers>> UpdateSysteUser(UpdateSystemUserDTO request, Int64 Id)
        {
            SystemUsers getExistingSystemUser;
            if (Id != 0)
            {
                getExistingSystemUser =await _unitOfWork.AuthRepository.GetById(Id);
                if (getExistingSystemUser != null)
                {
                    getExistingSystemUser.FullName = request.FullName ?? getExistingSystemUser.FullName;
                    getExistingSystemUser.Phone = request.Phone ?? getExistingSystemUser.Phone;
                    getExistingSystemUser.Email = request.Email ?? getExistingSystemUser.Email;
                    getExistingSystemUser.UpdatedBy = Id;
                    getExistingSystemUser.UserName = !request.UserName.IsNullOrEmpty() ? request.UserName : getExistingSystemUser.UserName;
                    var response = await _unitOfWork.AuthRepository.Update(getExistingSystemUser);
                    return response;
                }
                else
                {
                    return new ServiceResponse<SystemUsers>
                    {
                        Message = "User Not Found!"

                    };
                }

            }
            else
            {
                return new ServiceResponse<SystemUsers>
                {
                    Message = "User Not Updated!"

                };
            }
        }
        [HttpDelete("DeleteUser"), Authorize]
        public async Task<ServiceResponse<SystemUsers>> DeleteSystemUser(Int64 Id)
        {
            SystemUsers getExistingSystemUser;
            if (Id != 0)
            {
                getExistingSystemUser = await _unitOfWork.AuthRepository.GetById(Id);
                if (getExistingSystemUser != null)
                {
                    var response = await _unitOfWork.AuthRepository.Delete(Id);
                    response.Data = null;
                    response.Message = "User Deleted!";
                    return response;
                }
                else
                {
                    return new ServiceResponse<SystemUsers>
                    {
                        Message = "User Not Found!",
                        Success = false
                    };
                }
            }
            else
            {
                return new ServiceResponse<SystemUsers>
                {
                    Message = "User Not Deleted!",
                    Success = false
                };
            }
        }
        [HttpPost("ChangePassword"), Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> ChangeSysteUserPassword([FromBody] string newPassword)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var response = await _unitOfWork.AuthRepository.ChangePassword(int.Parse(userId), newPassword);

                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            return BadRequest();
        }
    }
}
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/files")]
[ApiController]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }


    [AllowAnonymous]
    [HttpGet("public/{fileName}")]
    public async Task<IActionResult> GetPublicFile(
    string fileName,
    [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var fileResponse = await _fileService.GetPublicFilePathAsync(fileName, language);

        if (!fileResponse.IsSuccess)
        {
            return NotFound(new ResponseDto<string>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("FileNotFound", language),
                Data = null
            });
        }

        var filePath = fileResponse.Data;
        if (!StaticFileHelper.IsAllowedFileType(filePath))
        {
            return BadRequest(new ResponseDto<string>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("InvalidFileType", language),
                Data = null
            });
        }

        var mimeType = StaticFileHelper.GetMimeType(filePath);
        return PhysicalFile(filePath, mimeType);
    }

    [HttpGet("protected/{fileName}")]
    public async Task<IActionResult> GetFile(
        string fileName,
        [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ResponseDto<string>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("UnauthorizedRequest", language),
                Data = null
            });
        }

        var fileResponse = await _fileService.GetFilePathIfAuthorizedAsync(userId, fileName, language);

        if (!fileResponse.IsSuccess)
        {
            return StatusCode(StatusCodes.Status403Forbidden, fileResponse);
        }

        var filePath = fileResponse.Data;
        if (filePath == null)
        {
            return NotFound(new ResponseDto<string>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("FileNotFound", language),
                Data = null
            });
        }

        if (!StaticFileHelper.IsAllowedFileType(filePath))
        {
            return BadRequest(new ResponseDto<string>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("InvalidFileType", language),
                Data = null
            });
        }

        var mimeType = StaticFileHelper.GetMimeType(filePath);
        return PhysicalFile(filePath, mimeType);
    }
}
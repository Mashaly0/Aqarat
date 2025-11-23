using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace Aqarat.Application.Interfaces
{
    public interface IFileService
    {
        Task<ResponseDto<string>> GetFilePathIfAuthorizedAsync(string userId, string fileName, string language);
        Task<ResponseDto<string>> GetPublicFilePathAsync(string fileName, string language);

    }
}
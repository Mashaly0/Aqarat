using Aqarat.Web.DTOs;
using Aqarat.Web.ViewModels;
using System.Text.Json;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiAccountService
    {
        Task<ResponseDto<object>> RegisterStep3Async(RegisterStep3ViewModel model);
        Task<ResponseDto<List<FalLicenseDto>>> GetFalLicensesAsync(string? language = null);
        Task<ResponseDto<object>> RegisterStep2Async(RegisterStep2ViewModel model);
        Task<ResponseDto<object>> RegisterAsync(RegisterDto dto, string? language = null);
        Task<ResponseDto<object>> LoginAsync(LoginRequestDto dto, string? language = null);
        Task<ResponseDto<object>> VerifyOtpAsync(VerifyOtpDto dto, string? language = null);
        Task<ResponseDto<JsonElement>> CheckPhoneStatusAsync(string phoneNumber, string? language = null);
        Task<List<MemberDto>> GetRegisteredMembersAsync(string? language = null);
        Task<List<MemberDto>> GetVotedMembersAsync(string? language = null);
    }

}

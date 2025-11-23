using Aqarat.Application.DTOs;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace Aqarat.Application.Interfaces
{
    public interface IAuthService
    {
        Task<ResponseDto<object>> BlockUserAsync(string PhoneNumber, string? reason, string language);
        Task<ResponseDto<object>> UnblockUserAsync(string PhoneNumber, string language);
        Task<ResponseDto<object>> GetLockStatusAsync(string PhoneNumber, string language);

        Task AssignUserToRoleAsync(string userIdentifier, Guid? userTypeId);
        Task<ResponseDto<object>> EnsureQrCodeExistsAsync(string userId);
        Task<ResponseDto<object>> GetQrCodeByUserIdAsync(string userId);
        Task<ResponseDto<object>> DeleteAccountAsync(string userId, string language);
        Task<ResponseDto<object>> RequestPhoneChangeOtpAsync(string userId, string newPhoneNumber, string language);
        Task<ResponseDto<object>> ConfirmPhoneChangeAsync(string userId, ConfirmPhoneChangeDto dto, string language);

        Task<ResponseDto<object>> UpdateUserProfileAsync(string userId, UpdateProfileDto dto, string language);
        Task<ResponseDto<object>> RegisterStepOneAsync(RegisterStepOneDto stepOneDto, string language);
        Task<ResponseDto<object>> RegisterStepTwoAsync(RegisterStepTwoDto stepTwoDto,
            IFormFile? commercialRegistrationDocument,
            IFormFile? businessLogo,
            string language
            );
        Task<ResponseDto<object>> RegisterStepThreeAsync(RegisterStepThreeDto model, string language);
        Task<ResponseDto<CheckPhoneResponseDto>> CheckPhoneAsync(string phoneNumber, string language);
        Task<ResponseDto<object>> LoginAsync(LoginDto loginDto, string language);
        Task<ResponseDto<object>> GenerateOtpAsync(string phoneNumber, string language);
        Task<ResponseDto<object>> VerifyOtpAsync(OtpVerificationDto otpVerificationDto, string language);
        Task<ResponseDto<object>> RefreshTokenAsync(string refreshToken, string language);
        Task<ResponseDto<object>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto, string language);
        Task<ResponseDto<object>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto, string language);
        Task<ResponseDto<object>> LogoutAsync(string userId, string language);
        Task<ResponseDto<List<FAL_LicenseDto>>> GetFALLicensesAsync(string language);
        Task<ResponseDto<List<FeaturedBrokerCommercialDto>>> GetLatestFeaturedBrokersAsync();
        Task<ResponseDto<List<FeaturedBrokerCommercialDto>>> GetAllFeaturedBrokersAsync();
    }
}
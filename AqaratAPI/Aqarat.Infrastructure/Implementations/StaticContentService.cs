using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Aqarat.Infrastructure.Implementations
{
    public class StaticContentService : IStaticContentService
    {
        private readonly ApplicationDbContext _dbContext;

        public StaticContentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseDto<string>> GetPolicyAsync(string key, string language)
        {
            var content = await _dbContext.StaticContents
                .Where(x => x.Key == key)
                .Select(x => language == "ar" ? x.ContentAr : x.ContentEn)
                .FirstOrDefaultAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Data = content ?? ""
            };
        }



        public async Task<ResponseDto<string>> GetTermsAndConditionsAsync(string language)
        {
            var content = await _dbContext.StaticContents
                .Where(x => x.Key == "TermsAndConditions")
                .Select(x => language == "ar" ? x.ContentAr : x.ContentEn)
                .FirstOrDefaultAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Data = content ?? ""
            };
        }

        public async Task<ResponseDto<string>> GetReturnPolicyAsync(string language)
        {
            var content = await _dbContext.StaticContents
                .Where(x => x.Key == "ReturnPolicy")
                .Select(x => language == "ar" ? x.ContentAr : x.ContentEn)
                .FirstOrDefaultAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Data = content ?? ""
            };
        }

        public async Task<ResponseDto<string>> GetPrivacyPolicyAsync(string language)
        {
            var content = await _dbContext.StaticContents
                .Where(x => x.Key == "PrivacyPolicy")
                .Select(x => language == "ar" ? x.ContentAr : x.ContentEn)
                .FirstOrDefaultAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Data = content ?? ""
            };
        }
    }
}
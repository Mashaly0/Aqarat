using Aqarat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IStaticContentService
    {
        Task<ResponseDto<string>> GetPolicyAsync(string key, string language);
        Task<ResponseDto<string>> GetTermsAndConditionsAsync(string language);
        Task<ResponseDto<string>> GetReturnPolicyAsync(string language);
        Task<ResponseDto<string>> GetPrivacyPolicyAsync(string language);
    }
}

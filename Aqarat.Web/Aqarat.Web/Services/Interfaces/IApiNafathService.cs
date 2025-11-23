using Aqarat.Web.DTOs;
using System.Threading.Tasks;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IApiNafathService
    {
        Task<ResponseDto<object>> CreateRequestAsync(string nationalId);
        Task<ResponseDto<object>> CheckStatusAsync(string nationalId, string transId, string random);
    }
}

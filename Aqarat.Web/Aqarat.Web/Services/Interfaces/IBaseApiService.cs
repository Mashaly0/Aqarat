using Aqarat.Web.DTOs;
using System.Net.Http;

namespace Aqarat.Web.Services.Interfaces
{
    public interface IBaseApiService
    {
        HttpClient CreateClient(string? language = null);
        Task<ResponseDto<T>> GetAsync<T>(string url, string? language = null);
        Task<ResponseDto<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest data, string? language = null);
        Task<ResponseDto<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest data, string? language = null);
        Task<ResponseDto<bool>> DeleteAsync(string url, string? language = null);
        Task<ResponseDto<T>> PostMultipartAsync<T>(string url, MultipartFormDataContent content, string? language = null);
        Task<ResponseDto<T>> PutMultipartAsync<T>(string url, MultipartFormDataContent content, string? language = null);


    }
}
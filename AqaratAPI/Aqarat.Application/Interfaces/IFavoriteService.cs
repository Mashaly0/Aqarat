using Aqarat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Interfaces
{
    public interface IFavoriteService
    {
        Task<ResponseDto<object>> ToggleFavoriteAsync(ToggleFavoriteDto dto, string language);
        Task<ResponseDto<List<PropertyLiteFavoriteDto>>> GetUserFavoritesAsync(string userId, string language);
        Task<ResponseDto<bool>> IsPropertyFavoritedAsync(string userId, long propertyId, string language);


    }
}

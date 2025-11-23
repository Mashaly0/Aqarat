using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Aqarat.Infrastructure.Extensions
{
    public static class ApplicationDbContextExtensions
    {
        /// <summary>
        /// يسترجع جميع السجلات بما فيها المحذوفة عبر إلغاء `HasQueryFilter()`
        /// </summary>
        public static IQueryable<T> IncludeDeleted<T>(this IQueryable<T> query) where T : class
        {
            return query.IgnoreQueryFilters();
        }
    }
}
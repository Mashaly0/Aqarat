using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Aqarat.Web.Helpers
{
    public static class AppConstants
    {
        // User Types
        public const string UserTypePropertySeeker = "11111111-1111-1111-1111-111111111111";
        public const string UserTypePropertyOwner = "22222222-2222-2222-2222-222222222222";
        public const string UserTypeBrokerCommercial = "33333333-3333-3333-3333-333333333333";
        public const string UserTypeBrokerIndividual = "44444444-4444-4444-4444-444444444444";

        public const string SuperAdmin = "Superadmin";
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string BrokerCommercial = "BrokerCommercial";
        public const string BrokerIndividual = "BrokerIndividual";
        public const string PropertyOwner = "PropertyOwner";
        public const string PropertySeeker = "PropertySeeker";
        public static readonly Guid SuperAdminId = Guid.Parse("90000000-0000-0000-0000-000000000001");
        public static readonly Guid AdminId = Guid.Parse("90000000-0000-0000-0000-000000000002");
        public static readonly Guid ModeratorId = Guid.Parse("90000000-0000-0000-0000-000000000003");
        public static readonly Guid BrokerComId = Guid.Parse("90000000-0000-0000-0000-000000000004");
        public static readonly Guid BrokerIndId = Guid.Parse("90000000-0000-0000-0000-000000000005");
        public static readonly Guid PropertyOwnerId = Guid.Parse("90000000-0000-0000-0000-000000000006");
        public static readonly Guid PropertySeekerId = Guid.Parse("90000000-0000-0000-0000-000000000007");


        // Helper method to render property attribute/feature type badge
        public static IHtmlContent RenderAttributeTypeBadge(this IHtmlHelper htmlHelper, byte type)
        {
            string label = "نوع غير معروف";
            string badgeClass = "bg-secondary";

            switch (type)
            {
                case 1:
                    label = "رقم";
                    badgeClass = "bg-info";
                    break;
                case 2:
                    label = "نعم / لا";
                    badgeClass = "bg-success";
                    break;
                case 3:
                    label = "اختيار من قائمة";
                    badgeClass = "bg-warning text-dark";
                    break;
                case 4:
                    label = "اختيار + نص";
                    badgeClass = "bg-primary";
                    break;
                case 5:
                    label = "اختيار + رقم";
                    badgeClass = "bg-primary";
                    break;
                case 6:
                    label = "اختيارات متعددة";
                    badgeClass = "bg-dark";
                    break;
                case 7:
                    label = "اختيارات + نص";
                    badgeClass = "bg-dark";
                    break;
                case 8:
                    label = "اختيارات + رقم";
                    badgeClass = "bg-dark";
                    break;
                case 9:
                    label = "زر + أيقونة";
                    badgeClass = "bg-secondary text-white";
                    break;
            }

            var html = $"<span class=\"badge {badgeClass}\">{label}</span>";
            return new HtmlString(html);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Domain.Entities
{
    public static class AppConstants
    {

        // Settings (General Configuration)
        public static readonly Guid SettingAdPricePerDay = Guid.Parse("00000000-0000-0000-0000-000000000001");
        public static readonly Guid SettingSystemProfitPercentage = Guid.Parse("00000000-0000-0000-0000-000000000002");
        public static readonly Guid SettingPropertyRequestPrice = Guid.Parse("00000000-0000-0000-0000-000000000003");
        public static readonly Guid SettingIsUnderMaintenance = Guid.Parse("00000000-0000-0000-0000-000000000004");


        // Property Categories
        public static readonly Guid ResidentialCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        public static readonly Guid CommercialCategoryId = Guid.Parse("10000000-0000-0000-0000-000000000002");

        // Property Types
        public static readonly Guid VillaTypeId = Guid.Parse("20000000-0000-0000-0000-000000000001");
        public static readonly Guid ApartmentTypeId = Guid.Parse("20000000-0000-0000-0000-000000000002");
        public static readonly Guid ShopTypeId = Guid.Parse("20000000-0000-0000-0000-000000000003");
        public static readonly Guid LandTypeId = Guid.Parse("20000000-0000-0000-0000-000000000004");

        // Property Attributes
        public static readonly Guid AreaAttributeId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        public static readonly Guid RoomsAttributeId = Guid.Parse("30000000-0000-0000-0000-000000000002");
        public static readonly Guid BathroomsAttributeId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        public static readonly Guid ElectricityAttributeId = Guid.Parse("30000000-0000-0000-0000-000000000004");

        // Property Features
        public static readonly Guid HasGardenFeatureId = Guid.Parse("40000000-0000-0000-0000-000000000001");
        public static readonly Guid HasSwimmingPoolFeatureId = Guid.Parse("40000000-0000-0000-0000-000000000002");
        public static readonly Guid HasGymFeatureId = Guid.Parse("40000000-0000-0000-0000-000000000003");
        public static readonly Guid HasParkingFeatureId = Guid.Parse("40000000-0000-0000-0000-000000000004");

        // Cities
        public static readonly int CityMeccaId = 6;
        public static readonly int CityMedinaId = 14;
        public static readonly int CityJeddahId = 18;
        public static readonly int CityTaifId = 5;
        public static readonly int CityRiyadhId = 3;
        public static readonly int CityDammamId = 13;

        // Districts

        //-------XX----------
        public static readonly int DistrictAziziyahId = 851;

        //-------XX----------
        public static readonly int DistrictRawdahId = 961;

        public static readonly int DistrictBaghdadiyahId = 8;


        //----------XX-----------
        public static readonly int DistrictSalamaId = 932;

        //----------XX-----------
        public static readonly int DistrictOlayaId = 75;

        //----------XX-----------
        public static readonly int DistrictDanahId = 1998;


        // FAL Licenses
        public static readonly Guid FalLicenseBrokerageMarketingId = Guid.Parse("80000000-0000-0000-0000-000000000001");
        public static readonly Guid FalLicenseFacilitiesManagementId = Guid.Parse("80000000-0000-0000-0000-000000000002");
        public static readonly Guid FalLicensePropertyManagementId = Guid.Parse("80000000-0000-0000-0000-000000000003");
        public static readonly Guid FalLicenseAuctionsId = Guid.Parse("80000000-0000-0000-0000-000000000004");
        public static readonly Guid FalLicenseConsultingId = Guid.Parse("80000000-0000-0000-0000-000000000005");
        public static readonly Guid FalLicenseAnalyticsId = Guid.Parse("80000000-0000-0000-0000-000000000006");

        // User Types
        public static readonly Guid UserTypePropertySeeker = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid UserTypePropertyOwner = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public static readonly Guid UserTypeBrokerCommercial = Guid.Parse("33333333-3333-3333-3333-333333333333");
        public static readonly Guid UserTypeBrokerIndividual = Guid.Parse("44444444-4444-4444-4444-444444444444");




        public const string SuperAdmin = "Superadmin";
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string BrokerCommercial = "BrokerCommercial";
        public const string BrokerIndividual = "BrokerIndividual";
        public const string PropertyOwner = "PropertyOwner";
        public const string PropertySeeker = "PropertySeeker";
        public static readonly string SuperAdminId = "90000000-0000-0000-0000-000000000001";
        public static readonly string AdminId = "90000000-0000-0000-0000-000000000002";
        public static readonly string ModeratorId = "90000000-0000-0000-0000-000000000003";
        public static readonly string BrokerComId = "90000000-0000-0000-0000-000000000004";
        public static readonly string BrokerIndId = "90000000-0000-0000-0000-000000000005";
        public static readonly string PropertyOwnerId = "90000000-0000-0000-0000-000000000006";
        public static readonly string PropertySeekerId = "90000000-0000-0000-0000-000000000007";



        // Property Status
        public const byte UnderReviewStatusId = 0;
        public const byte ApprovedStatusId = 1;
        public const byte RejectedStatusId = 2;

    }

}

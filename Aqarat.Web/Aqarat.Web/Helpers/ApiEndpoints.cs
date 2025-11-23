namespace Aqarat.Web.Helpers
{
    public static class ApiEndpoints
    {
        //ApiAccountService
        public const string RegisterStep1 = "/api/auth/register-step1";
        public const string RegisterStep2 = "/api/auth/register-step2";
        public const string Login = "/api/auth/login";
        public const string VerifyOtp = "/api/auth/verify-otp";
        public const string CheckPhoneStatus = "/api/auth/check-phone";
        public const string GetRegisteredMembers = "/api/DistrictRating/registered-members";
        public const string GetVotedMembers = "/api/DistrictRating/voted-members";
        public const string RegisterStep3 = "/api/auth/register-step3";
        public const string CreatePropertyStepOne = "/api/properties/addpropertystep1";
        public const string CreatePropertyStepThree = "/api/properties/addpropertystep2";
        public const string CreatePropertyStepFour = "/api/properties/addpropertystep3";
        public const string CreatePropertyStepFive = "/api/properties/addpropertystep4";
        public const string CreatePropertyStepSix = "/api/properties/addpropertystep5";
        public const string FinalizePropertyAsync = "/api/properties/addpropertyfinalize";
        public const string CreatePropertyRequest = "/api/propertyrequests";
        public const string CreateAdvertisement = "/api/advertisements";
        public const string GetFullPropertyDetailsForEdit = "/api/properties/{0}/full-details-for-edit";
        public const string EditProperty = "/api/properties/edit-property";
        public const string GetPropertyRequestById = "/api/propertyrequests/{0}/full";
        public const string EditPropertyRequest = "/api/propertyrequests/edit";


        public const string GetUserApprovedAds = "/api/advertisements/get-user-approved-ads";
        public const string GetUserUnderReviewAds = "/api/advertisements/get-user-under-review-ads";
        public const string GetUserRejectedAds = "/api/advertisements/get-user-rejected-ads";



        public const string UpdateUserForAdmin = "/api/web-dashboard/update-user";
        public const string GetUserDetailsForAdmin = "/api/web-dashboard/get-user-details-for-admin";
        public const string GetPolicy = "/api/staticcontent/{0}";
        public const string GetPropertyDetails = "/api/properties/{0}";
        public const string GetBusinessOwnerInfo = "/api/properties/business-owner-info/{0}?lang={1}";
        public const string NafathCreateRequest = "/api/nafath/create-request";
        public const string NafathCheckStatus = "/api/nafath/check-status";


    }
}

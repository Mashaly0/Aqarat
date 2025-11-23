using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.Utilities
{

    public static class LocalizationHelper
    {
        private static readonly Dictionary<string, (string en, string ar)> _messages = new();

        static LocalizationHelper()
        {
            // قائمة الرسائل المحلية
            var messagesToAdd = new List<(string Key, string En, string Ar)>
            {
                                // 🔹 ترجمات الحظر (Block)
                ( "AccountDeleted", "The account has been deleted.", "تم حذف الحساب بنجاح." ),
                ( "AccountBlockedContactSupport", "Your account has been blocked. Please contact support.", "تم حظر حسابك. يرجى التواصل مع الدعم الفني." ),
                ( "UserBlockedSuccess", "User has been blocked successfully.", "تم حظر المستخدم بنجاح." ),
                ( "UserAlreadyBlocked", "User is already blocked.", "المستخدم محظور بالفعل." ),
                ( "UserUnblockedSuccess", "User has been unblocked successfully.", "تم رفع الحظر عن المستخدم بنجاح." ),
                ( "UserAlreadyUnblocked", "User is already unblocked.", "المستخدم غير محظور." ),
                ( "InvalidRatingValue", "All rating criteria must be filled.", "يجب تعبئة جميع عناصر التقييم." ),
                ( "WeakPassword", "Password must be at least 6 characters long, contain an uppercase letter, a lowercase letter, and at least one digit.", "كلمة المرور يجب أن تحتوي على 6 أحرف على الأقل، حرف كبير، حرف صغير، ورقم واحد على الأقل."),
                ( "UserRegistered", "User registered successfully.", "تم تسجيل المستخدم بنجاح." ),
                ( "InvalidLogin", "Invalid phone number or password.", "رقم الهاتف أو كلمة المرور غير صحيحة." ),
                ( "PhoneNotVerified", "Phone not verified. Please verify your phone first.", "الهاتف غير موثق. يرجى التحقق من الهاتف أولاً." ),
                ( "OtpSent", "OTP has been sent successfully.", "تم إرسال رمز التحقق بنجاح." ),
                ( "OtpVerified", "OTP verified successfully.", "تم التحقق من الرمز بنجاح." ),
                ( "OtpInvalid", "Invalid OTP or OTP expired.", "رمز التحقق غير صحيح أو منتهي الصلاحية." ),
                ( "OtpStillValid", "A previously sent OTP is still valid. Please use the existing OTP to reset your password, or wait until it expires.", "رمز التحقق الذي تم إرساله مسبقًا لا يزال صالحًا. استخدمه لإعادة تعيين كلمة المرور أو انتظر حتى تنتهي صلاحيته." ),
                ( "OtpMessage", "Your verification code is {0}.", "رمز التحقق الخاص بك هو {0}." ),
                ( "OtpMessageForAccountVerification", "Your verification code to verify your account on MAQRAT is: {0}","رمز التحقق لتوثيق حسابكم في منصة MAQRAT هو: {0}" ),
                ( "PhoneRequired", "Phone number is required.", "رقم الهاتف مطلوب." ),
                ( "PhoneAlreadyRegistered", "Phone number is already registered.", "رقم الهاتف مسجل بالفعل." ),
                ( "InvalidUserType", "User Type '(0)' is invalid.", "نوع المستخدم '(0)' غير صالح." ),
                ( "CommercialNumberExists", "The Commercial Registration Number is already in use.", "رقم السجل التجاري مستخدم بالفعل." ),
                ( "RegistrationStep2Completed", "Step 2 completed. User is now fully registered and logged in.", "اكتملت الخطوة 2. المستخدم الآن مسجل بالكامل وتم تسجيل الدخول." ),
                ( "UserNotFound", "User not found.", "المستخدم غير موجود." ),
                ( "TokenRefreshed", "Token refreshed successfully.", "تم تحديث التوكن بنجاح." ),
                ( "LogoutSuccess", "Logged out successfully.", "تم تسجيل الخروج بنجاح." ),
                ( "UserStepTwoIncomplete", "User is registered and phone is verified, but step 2 registration is not completed.","المستخدم مسجل وتم التحقق من الهاتف، ولكن لم يكتمل تسجيل الخطوة الثانية." ),
                ( "UserFullyRegistered", "User is registered, completed all steps, and phone is verified.","المستخدم مسجل، وأكمل جميع الخطوات، وتم توثيق الهاتف." ),
                ( "AccountLocked", "Your account is locked due to multiple failed login attempts. Try again later.", "تم قفل حسابك بسبب محاولات تسجيل دخول فاشلة متعددة. حاول مرة أخرى لاحقًا." ),
                ( "AccountLockedRetry", "Your account is now locked due to multiple failed login attempts. Please wait 5 minutes before trying again.", "تم قفل حسابك الآن بسبب محاولات تسجيل دخول فاشلة متعددة. يرجى الانتظار 5 دقائق قبل المحاولة مرة أخرى." ),
                ( "LoginSuccess", "Login successful.", "تم تسجيل الدخول بنجاح." ),
                ( "InvalidRefreshToken", "Invalid or expired refresh token.", "رمز التحديث غير صالح أو منتهي الصلاحية." ),
                ( "StepOneCompleted", "Step One completed. Draft property created.", "تم إكمال الخطوة الأولى. تم إنشاء العقار كمسودة." ),
                ( "StepTwoCompleted", "Step Two completed. Category, type, and additional details updated.", "تم إكمال الخطوة الثانية. تم تحديث الفئة والنوع والتفاصيل الإضافية." ),
                ( "DraftPropertyNotFound", "Draft property not found.", "لم يتم العثور على العقار كمسودة." ),
                ( "StepThreeCompleted", "Step Three completed. Property features updated.", "تم إكمال الخطوة الثالثة. تم تحديث ميزات العقار." ),
                ( "NoMediaFileProvided", "No media file provided.", "لم يتم توفير ملف وسائط." ),
                ( "FileUploadFailed", "Failed to upload the file.", "فشل في تحميل الملف." ),
                ( "StepFourCompleted", "Step Four completed. Media uploaded successfully.", "اكتملت الخطوة الرابعة. تم تحميل الوسائط بنجاح." ),
                ( "StepFiveCompleted", "Step Five completed. Additional details updated.", "اكتملت الخطوة الخامسة. تم تحديث التفاصيل الإضافية." ),
                ( "NotAvailable", "N/A", "غير متوفر" ),
                ( "NoAttributesFound", "No attributes found for this category and type.", "لم يتم العثور على خصائص لهذا النوع والفئة." ),
                ( "PropertyFinalized", "Property finalized and Under Review.", "تم إكمال العقار وهو الآن قيد المراجعة." ),
                ( "PropertyIncomplete", "Property details are incomplete. Complete all required steps before finalizing.", "بيانات العقار غير مكتملة. يرجى استكمال جميع الخطوات المطلوبة قبل الإتمام." ),
                ( "NoPropertyTypesFound", "No property types found for this category.", "لم يتم العثور على أنواع العقارات لهذه الفئة." ),
                ( "PropertyTypesFetched", "Property types retrieved successfully.", "تم جلب أنواع العقارات بنجاح." ),
                ( "NoPropertyAttributesFound", "No property attributes found for this category and type.", "لم يتم العثور على خصائص للعقار لهذا التصنيف والنوع." ),
                ( "PropertyAttributesFetched", "Property attributes retrieved successfully.", "تم جلب خصائص العقار بنجاح." ),
                ( "NoPropertyFeaturesFound", "No property features found for this category and type.", "لم يتم العثور على ميزات لهذا النوع والفئة." ),
                ( "PropertyFeaturesFetched", "Property features fetched successfully.", "تم جلب ميزات العقار بنجاح." ),
                ( "NoCitiesFound", "No cities found.", "لم يتم العثور على مدن." ),
                ( "CitiesFetched", "Cities fetched successfully.", "تم جلب قائمة المدن بنجاح." ),
                ( "NoDistrictsFound", "No districts found for this city.", "لم يتم العثور على أحياء لهذه المدينة." ),
                ( "DistrictsFetched", "Districts fetched successfully.", "تم جلب قائمة الأحياء بنجاح." ),
                ( "NoPropertiesFound", "No properties found.", "لم يتم العثور على عقارات." ),
                ( "PropertiesFetched", "Properties fetched successfully.", "تم جلب قائمة العقارات بنجاح." ),
                ( "NoPropertyMediaFound", "No media found for this property.", "لم يتم العثور على وسائط لهذا العقار." ),
                ( "PropertyMediaFetched", "Property media fetched successfully.", "تم جلب وسائط العقار بنجاح." ),
                ( "AccessDeniedFile", "Access denied. You do not own this file.", "تم رفض الوصول. لا تمتلك هذا الملف." ),
                ( "FileNotFound", "File not found.", "الملف غير موجود." ),
                ( "FileFound", "File found successfully.", "تم العثور على الملف بنجاح." ),
                ( "PhoneNotRegistered", "Phone number is not registered. Please sign up first.", "رقم الهاتف غير مسجل. يرجى التسجيل أولاً."),
                ( "UnauthorizedRequest", "Unauthorized request. Please log in to access this resource.", "طلب غير مصرح به. يرجى تسجيل الدخول للوصول إلى هذا المورد."),
                ("FavoriteAdded", "Property added to favorites.", "تمت إضافة العقار إلى المفضلة."),
                ("FavoriteRemoved", "Property removed from favorites.", "تمت إزالة العقار من المفضلة."),
                ("FavoriteError", "An error occurred while updating favorites.", "حدث خطأ أثناء تحديث المفضلة."),
                ("FavoriteNotFound", "Favorite entry not found.", "لم يتم العثور على العقار في المفضلة."),
                ( "FavoriteExists", "Property is in favorites.", "العقار موجود في المفضلة." ),
                ( "FavoriteNotExists", "Property is not in favorites.", "العقار غير موجود في المفضلة." ),
                ( "ContactLogged", "Contact activity has been logged successfully.", "تم تسجيل عملية التواصل بنجاح." ),
                ( "PropertyNotFound", "Property not found.", "العقار غير موجود." ),
                ("PhoneNumberUpdated", "Phone number updated successfully.", "تم تحديث رقم الجوال بنجاح."),
                ( "ContactMessageReceived", "Your message has been received. We will contact you soon.", "تم استلام رسالتك، وسنقوم بالتواصل معك قريبًا." ),
                ("InvalidPhoneFormat", "Invalid Saudi phone number format. It should start with 05 and be 10 digits.", "صيغة رقم الجوال السعودي غير صحيحة. يجب أن يبدأ بـ 05 ويتكون من 10 أرقام."),
                ( "NotificationCreated", "Notification created successfully.", "تم إنشاء الإشعار بنجاح." ),
                ( "NotificationNotFound", "Notification not found.", "الإشعار غير موجود." ),
                ( "NotificationMarkedRead", "Notification marked as read.", "تم تحديد الإشعار كمقروء." ),
                ( "AllNotificationsDeleted", "All notifications have been deleted successfully.", "تم حذف جميع الإشعارات بنجاح." ),
                ( "NoNotificationsFound", "No notifications found for this user.", "لم يتم العثور على إشعارات لهذا المستخدم." ),
                ( "AccountDeletedContactSupport", "Your account has been deleted. Please contact support.", "تم حذف حسابك. الرجاء التواصل مع الدعم." ),
                ( "PropertyAttributeCreated", "Property attribute created successfully.", "تم إنشاء خاصية العقار بنجاح." ),
                ( "PropertyAttributeUpdated", "Property attribute updated successfully.", "تم تعديل خاصية العقار بنجاح." ),
                ( "PropertyAttributeDeleted", "Property attribute deleted successfully.", "تم حذف خاصية العقار بنجاح." ),
                ( "PropertyAttributeNotFound", "Property attribute not found.", "لم يتم العثور على خاصية العقار." ),
                ( "PropertyFeatureCreated", "Property feature created successfully.", "تم إنشاء ميزة العقار بنجاح." ),
                ( "PropertyFeatureUpdated", "Property feature updated successfully.", "تم تعديل ميزة العقار بنجاح." ),
                ( "PropertyFeatureDeleted", "Property feature deleted successfully.", "تم حذف ميزة العقار بنجاح." ),
                ( "PropertyFeatureNotFound", "Property feature not found.", "لم يتم العثور على ميزة العقار." ),
                ( "PropertyFeatureFetched", "Property feature fetched successfully.", "تم جلب ميزة العقار بنجاح." ),
                ( "PropertyTypeCreated", "Property type created successfully.", "تم إنشاء نوع العقار بنجاح." ),
                ( "PropertyTypeUpdated", "Property type updated successfully.", "تم تعديل نوع العقار بنجاح." ),
                ( "PropertyTypeDeleted", "Property type deleted successfully.", "تم حذف نوع العقار بنجاح." ),
                ( "PropertyTypeNotFound", "Property type not found.", "لم يتم العثور على نوع العقار." ),
                ( "CityCreated", "City created successfully.", "تم إنشاء المدينة بنجاح." ),
                ( "CityUpdated", "City updated successfully.", "تم تعديل المدينة بنجاح." ),
                ( "CityDeleted", "City deleted successfully.", "تم حذف المدينة بنجاح." ),
                ( "CityNotFound", "City not found.", "لم يتم العثور على المدينة." ),
                ( "DistrictCreated", "District created successfully.", "تم إنشاء الحي بنجاح." ),
                ( "DistrictUpdated", "District updated successfully.", "تم تعديل الحي بنجاح." ),
                ( "DistrictDeleted", "District deleted successfully.", "تم حذف الحي بنجاح." ),
                ( "DistrictNotFound", "District not found.", "لم يتم العثور على الحي." ),
                ( "AqaratUniqueIdRequired", "Aqarat Unique ID is required.", "رقم معرف العقار مطلوب." ),
                ( "UserIdRequired", "User ID is required.", "معرف المستخدم مطلوب." ),
                ( "PropertyAdditionalDetailsFetched", "Property additional details fetched successfully.", "تم جلب التفاصيل الإضافية للعقار بنجاح." ),
                ( "PropertyBoundariesFetched", "Property boundaries fetched successfully.", "تم جلب حدود العقار بنجاح." ),
                ( "PropertyMediaDeleted", "Property media deleted successfully.", "تم حذف ملف الوسائط بنجاح." ),
                ( "PropertyUpdated", "Property updated successfully.", "تم تحديث العقار بنجاح." ),
                ( "PropertyDetailsFetched", "Property details fetched successfully.", "تم جلب تفاصيل العقار بنجاح." ),
                ( "PropertyDeleted", "Property deleted successfully.", "تم حذف العقار بنجاح." ),
                ( "PropertyOrOwnerNotFound", "Property or business owner not found.", "لم يتم العثور على العقار أو صاحب النشاط." ),
                ( "BusinessOwnerFetched", "Business owner information fetched successfully.", "تم جلب معلومات صاحب النشاط بنجاح." )
            };

            // إضافة الرسائل إلى القاموس مع التحقق من عدم التكرار
            foreach (var (key, en, ar) in messagesToAdd)
            {
                if (!_messages.ContainsKey(key))
                {
                    _messages.Add(key, (en, ar));
                }
                else
                {
                    //Console.WriteLine($"⚠ Warning: Duplicate key detected -> {key} (Skipping duplicate entry)");
                }
            }
        }

        public static string GetLocalizedMessage(string key, string language)
        {
            if (_messages.TryGetValue(key, out var message))
            {
                return language == "ar" ? message.ar : message.en;
            }
            else
            {
                Console.WriteLine($" Warning: Localization key '{key}' not found. Returning default key.");
                return key; // إرجاع المفتاح نفسه إذا لم يتم العثور عليه لتجنب الأخطاء
            }
        }
    }


}
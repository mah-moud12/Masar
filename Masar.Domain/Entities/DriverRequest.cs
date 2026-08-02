using Masar.Domain.Enums;

namespace Masar.Domain.Entities
{
    public class DriverRequest : BaseEntity<int>
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Country { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DriverRequestStatus Status { get; set; }


        public string ModelCar { get; set; } = default!;      // موديل السيارة (مثلاً Toyota Corolla)
        public string LicensePlate { get; set; } = default!;  // رقم اللوحة
        public int YearModel { get; set; }                    // سنة الصنع
        public VehicleType VehicleType { get; set; }          // نوع المركبة (ملاكي، ميكروباص، إلخ)

        // بيانات رخصة القيادة والخبرة
        public double Licences { get; set; }                  // رقم رخصة القيادة
        public int ExpireYear { get; set; }                   // سنة انتهاء الرخصة
        public string DrivingExperience { get; set; } = default!; // سنوات الخبرة أو وصف الخبرة
        public float Rating { get; set; } = 0;                // التقييم المبدئي (اختياري)

        // المستندات والصور (روابط Files/URLs)
        public string PersonalPhoto { get; set; } = default!;    // الصورة الشخصية
        public string? PhotoCar { get; set; }                    // صورة السيارة
        public string? CarLicensePhoto { get; set; }             // صورة رخصة السيارة
        public string? DriveLicensePhoto { get; set; }           // صورة رخصة القيادة
        public string DrugTestPhoto { get; set; } = default!;    // صورة تحليل المخدرات
        public string? NationalId { get; set; }                  // صورة الرقم القومي
        public string? CriminalRecord { get; set; }
    }
}
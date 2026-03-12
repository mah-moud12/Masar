using Masar.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public class Report : BaseEntity<int>
    {
        // Id => Report_Id
        public SeverityLevel SeverityLevel { get; set; }  //  شده خطورة المشكلة 
        public string Description { get; set; } = default!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public ReportStatus ReportStatus { get; set; }
        #region Relationships

        #region Report - Admin
        public int? Admin_Id { get; set; }
        public Admin? Admin { get; set; }
        #endregion

        #region Report - EndUser
        public int EndUser_Id { get; set; }
        public EndUser EndUser { get; set; } = null!;
        #endregion
        #endregion
    }
}

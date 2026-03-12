using Masar.Shared.Enums;
using Masar.Shared.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface IReportServices
    {
        public Task<bool> CreateReportAsync(int userId, ReportCreateDTO reportDTO);
        public Task<ReportDTO> GetReportByIdAsync(int reportId);
        public Task<IEnumerable<ReportDTO>> GetAllReportsAsync(ReportStatus? status = null);
        public Task<ReportUpdateDTO> GetReportToUpdate(int reportId);
        public Task<bool> UpdateReportStatusAsync(int reportId, ReportUpdateDTO update, int adminId);
        public Task<bool> RejectReportAsync(int reportId);
        public  Task<IEnumerable<ReportDTO>> GetReportsByEndUserAsync(int endUserId, ReportStatus? status = null);
    }
}

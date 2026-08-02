using AutoMapper;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Services.Exceptions;
using Masar.Services_Abstraction;
using Masar.Shared.Enums;
using Masar.Shared.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services
{
    public class ReportServices : IReportServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReportServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ReportDTO>> GetAllReportsAsync(ReportStatus? status = null)
        {
            var reports = await _unitOfWork.GetGenericRepository<Report, int>().GetAllAsync();
            if (reports is null) throw new ReportNotFound();
            if(status is not null)
            {
                reports = reports.Where(r => r.ReportStatus == (Domain.Enums.ReportStatus)status.Value);
            }
            return _mapper.Map<IEnumerable<Report>, IEnumerable<ReportDTO>>(reports);
        }
        public async Task<IEnumerable<ReportDTO>> GetReportsByEndUserAsync(int endUserId, ReportStatus? status = null)
        {
            var reportsByUser =await  _unitOfWork.GetGenericRepository<Report, int>().GetAllAsync(r => r.EndUser_Id == endUserId);
            if (reportsByUser is null || !reportsByUser.Any()) throw new ReportNotFound();

            if (status is not null)
            {
                reportsByUser = reportsByUser.Where(r => r.ReportStatus== (Domain.Enums.ReportStatus)status.Value);
            }
            return _mapper.Map<IEnumerable<Report>, IEnumerable<ReportDTO>>(reportsByUser);
        }
        public async Task<ReportDTO> GetReportByIdAsync(int reportId)
        {
            var report  = await _unitOfWork.GetGenericRepository<Report, int>().GetByIdAsync(reportId);
            if (report is null) throw new ReportNotFound(reportId);
            return _mapper.Map<Report, ReportDTO>(report);
        }
        public async Task<bool> CreateReportAsync(int userId, ReportCreateDTO reportDTO)
        {
            var report =await _unitOfWork.GetGenericRepository<Report, int>()
                .GetAllAsync(X=>X.EndUser_Id == userId && X.ReportStatus == Domain.Enums.ReportStatus.Pending);
            if (report.Any()) throw new InvalidOperation("User already has a pending report.");
            
            var newReport = _mapper.Map<ReportCreateDTO, Report>(reportDTO);
            newReport.EndUser_Id = userId;
            newReport.Admin_Id = null;
            newReport.ReportStatus = Domain.Enums.ReportStatus.Pending;
            await _unitOfWork.GetGenericRepository<Report, int>().AddAsync(newReport);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
        public async Task<ReportUpdateDTO> GetReportToUpdate(int reportId)
        {
            var report =await _unitOfWork.GetGenericRepository<Report, int>().GetByIdAsync(reportId);
            if (report is null) throw new ReportNotFound(reportId);

            return _mapper.Map<Report, ReportUpdateDTO>(report);
        }
        public async Task<bool> UpdateReportStatusAsync(int reportId, ReportUpdateDTO update, int adminId)
        {
            var report = await _unitOfWork.GetGenericRepository<Report, int>().GetByIdAsync(reportId);
            if (report is null) throw new ReportNotFound(reportId);
            report.ReportStatus = (Domain.Enums.ReportStatus)update.Status;
            report.Admin_Id = adminId;
            report.UpdateAt = DateTime.UtcNow;
            _unitOfWork.GetGenericRepository<Report, int>().Update(report);
            return await _unitOfWork.SaveChangesAsync()>0;
        }
        public async Task<bool> RejectReportAsync(int reportId)
        {
            var report =await _unitOfWork.GetGenericRepository<Report, int>().GetByIdAsync(reportId);
            if (report is null) throw new ReportNotFound(reportId);
            report.ReportStatus = Domain.Enums.ReportStatus.Rejected;
            report.UpdateAt = DateTime.UtcNow;
            _unitOfWork.GetGenericRepository<Report, int>().Update(report);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}

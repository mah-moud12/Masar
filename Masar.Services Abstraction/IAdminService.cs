using Masar.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface IAdminService
    {
        public Task<bool> ApproveDriverAsync(int requestId);
        public Task RejectDriverAsync(int requestId);
        public Task<IEnumerable<DriverRequestDTO>> GetAllDriverRequestsAsync(DriverRequestQueryParams queryParams);
        public Task<IEnumerable<DriverRequestDTO>> GetPendingDriverRequestsAsync(DriverRequestQueryParams queryParams);
        public Task<IEnumerable<DriverRequestDTO>> GetRejectedDriverRequestsAsync(DriverRequestQueryParams queryParams);
        public Task<IEnumerable<DriverRequestDTO>> GetApprovedDriverRequestsAsync(DriverRequestQueryParams queryParams);
        public  Task<DriverRequestDTO?> GetDriverRequestByIdAsync(int requestId);

    }
}

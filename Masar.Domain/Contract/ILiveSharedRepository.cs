using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface ILiveSharedRepository
    {
        public Task<IEnumerable<LiveShared>> GetCaregiversByUserIdAsync(int endUserId);
        public Task<IEnumerable<LiveShared>> GetCaregiversByIdAsync(int caregiverId);
        public Task<IEnumerable<LiveShared>> GetEndUsersByCaregiverIdAsync(int caregiverId);
        public Task AddAsync(LiveShared liveShared);
    }
}

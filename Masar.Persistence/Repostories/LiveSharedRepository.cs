using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Masar.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Masar.Persistence.Repostories
{
    public class LiveSharedRepository : ILiveSharedRepository
    {
        private readonly MasarDbContext _dbContext;

        public LiveSharedRepository(MasarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(LiveShared liveShared)
        {
            await _dbContext.Set<LiveShared>().AddAsync(liveShared);
        }

        public async Task<IEnumerable<LiveShared>> GetEndUsersByCaregiverIdAsync(int caregiverId)
        {
            return await _dbContext.Set<LiveShared>()
                .Include(ls => ls.EndUser)
                .ThenInclude(u => u.DriverRequests)
                .Where(ls => ls.Cav_Id == caregiverId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LiveShared>> GetCaregiversByUserIdAsync(int endUserId)
        {
            return await _dbContext.Set<LiveShared>()
                .Include(ls => ls.Caregiver)
                .Where(ls => ls.EndUser_Id == endUserId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LiveShared>> GetCaregiversByIdAsync(int caregiverId)
        {
            return await _dbContext.Set<LiveShared>()
                .Include(ls => ls.Caregiver)
                .Where(ls => ls.Cav_Id == caregiverId)
                .ToListAsync();
        }
    }
}
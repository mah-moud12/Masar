using Masar.Shared.DriverModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface IDriverServices
    {
        public Task<IEnumerable<DriverDTO>?> GetAllDriverAsync();
        public Task<DriverDTO?> GetDriverDetailsAsync(int id);
        public Task<bool> AddDriverAsync(CreateDriverDTO createDTO);
        public Task<DriverUpdateViewModelDTO?> GetDriverTOUpdateAsync(int id);
        public Task<bool> UpdateDriverAsync(int id, DriverUpdateViewModelDTO DriverUpdateView);
        Task<bool> UpdateVehicleDetailsAsync(int id, UpdateVehicleDetailsDTO vehicleDetailsDTO);
        public Task<bool> DeleteDriverAsync(int id);
    }
}

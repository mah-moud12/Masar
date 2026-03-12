using Masar.Presentation.Attributes;
using Masar.Services_Abstraction;
using Masar.Shared.DriverModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriverController : ControllerBase
    {
        private readonly IDriverServices _driverServices;
        public DriverController(IDriverServices driverServices)
        {
            _driverServices = driverServices;
        }

        [HttpGet]
        //[RedisAtrribute]
        public async Task<ActionResult<IEnumerable<DriverDTO>>> GetAllDriver()
        {
            var drivers = await _driverServices.GetAllDriverAsync();
            return Ok(drivers);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DriverDTO>> GetDriver(int id)
        {
            var drivers = await _driverServices.GetDriverDetailsAsync(id);
            return Ok(drivers);
        }
        [HttpPost]
        public async Task<ActionResult<bool>> AddDriver(CreateDriverDTO createDTO)
        {
            var driver = await _driverServices.AddDriverAsync(createDTO);
            return Ok(driver);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateDriver(int id, DriverUpdateViewModelDTO driverDTO)
        {
            var driver = await _driverServices.UpdateDriverAsync(id, driverDTO);
            return Ok(driver);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteDriver(int id)
        {
            var driver = await _driverServices.DeleteDriverAsync(id);
            return Ok(driver);
        }
        [HttpGet("for-update/{id}")]
        public async Task<ActionResult<DriverUpdateViewModelDTO>> GetDriverToUpdate(int id)
        {
            var driver = await _driverServices.GetDriverTOUpdateAsync(id);
            return Ok(driver);
        }

    }
}

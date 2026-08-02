using Microsoft.AspNetCore.Mvc;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using System.Threading.Tasks;
using System.Linq;

namespace Masar.Web.Controllers
{
    public class SOSAlertsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SOSAlertsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Details(int id)
        {
            var alerts = await _unitOfWork.GetGenericRepository<SOS_Alert, int>().GetAllAsync(s => s.Id == id);
            var alert = alerts.FirstOrDefault();

            if (alert == null)
            {
                return NotFound();
            }

            var users = await _unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.Id == alert.EndUser_Id);
            ViewBag.EndUser = users.FirstOrDefault();

            return View(alert);
        }
    }
}
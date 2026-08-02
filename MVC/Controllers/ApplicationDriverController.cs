using Masar.Services_Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class ApplicationDriverController : Controller
    {
        private readonly IAdminService _adminService;

        public ApplicationDriverController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<ActionResult> Index(DriverRequestQueryParams queryParams)
        {
            var pendingDriverRequests = await _adminService.GetPendingDriverRequestsAsync(queryParams);
            var approvedDriverRequests = await _adminService.GetApprovedDriverRequestsAsync(queryParams);
            var rejectedDriverRequests = await _adminService.GetRejectedDriverRequestsAsync(queryParams);

            ViewBag.CountPendingRequests = pendingDriverRequests.Count();
            ViewBag.CountApprovedRequests = approvedDriverRequests.Count();
            ViewBag.CountRejectedRequests = rejectedDriverRequests.Count();

            int totalItems = ViewBag.CountPendingRequests + ViewBag.CountApprovedRequests + ViewBag.CountRejectedRequests;

            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)queryParams.PageSize);
            ViewBag.CurrentPage = queryParams.PageIndex;
            ViewBag.CurrentSearch = queryParams.Search;

            var allRequests = await _adminService.GetAllDriverRequestsAsync(queryParams);

            return View(allRequests);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            try
            {
                var result = await _adminService.ApproveDriverAsync(id);
                if (result)
                {
                    return Json(new { success = true, message = "Driver request approved successfully." });
                }
                return Json(new { success = false, message = "Failed to approve driver." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id)
        {
            try
            {
                await _adminService.RejectDriverAsync(id);
                return Json(new { success = true, message = "Driver request rejected successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<ActionResult> ViewDetails(int id)
        {
            var driverRequest = await _adminService.GetDriverRequestByIdAsync(id);
            if (driverRequest == null)
            {
                return NotFound();
            }
            return View(driverRequest);
        }
    }
}
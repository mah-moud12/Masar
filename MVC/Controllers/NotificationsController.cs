using Masar.Services_Abstraction;
using Microsoft.AspNetCore.Mvc;
using Masar.Shared.Notification;
using Masar.Persistence.Repostories;
using Masar.Domain.Contract;
using Masar.Domain.Entities;
using System.Security.Claims;

namespace Masar.Web.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork unitOfWork;

        public NotificationsController(INotificationService notificationService, IUnitOfWork unitOfWork)
        {
            _notificationService = notificationService;
            this.unitOfWork = unitOfWork;
        }

        private async Task<int> GetCurrentAdminIdAsync()
        {
            var appUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(appUserId)) return 0;

            var admins = await unitOfWork.GetGenericRepository<Admin, int>().GetAllAsync(a => a.ApplicationUserId == appUserId);
            return admins.FirstOrDefault()?.Id ?? 0;
        }

        // التعديل الأساسي هنا لربط التحويل بالـ SOSAlertsController الجديد مباشرة وبشكل صريح
        public async Task<IActionResult> Details(string id, string type)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Index");
            }

            if (type == "SOSAlert" || type == "EmergencyAlert")
            {
                if (int.TryParse(id, out int sosId))
                {
                    return RedirectToAction("Details", "SOSAlerts", new { id = sosId });
                }
            }
            else if (type == "TripAlert" || type == "NewTrip")
            {
                if (int.TryParse(id, out int tripId))
                {
                    return RedirectToAction("Details", "Trips", new { id = tripId });
                }
            }
            else if (type == "NewUser" || type == "UserRegister")
            {
                return RedirectToAction("Details", "EndUsers", new { id = id });
            }

            return RedirectToAction("Index", "Dashboard");
        }

        public async Task<IActionResult> Index()
        {
            int adminId = await GetCurrentAdminIdAsync();
            if (adminId == 0) return RedirectToAction("Login", "Admin");

            var notifications = await _notificationService.GetUserNotificationsAsync(adminId);

            foreach (var noti in notifications)
            {
                EndUser? endUser = null;

                if (!string.IsNullOrEmpty(noti.TargetId))
                {
                    var endUsers = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.ApplicationUserId == noti.TargetId);
                    endUser = endUsers.FirstOrDefault();

                    if (endUser == null && int.TryParse(noti.TargetId, out int tripId))
                    {
                        var trips = await unitOfWork.GetGenericRepository<Trip, int>().GetAllAsync(t => t.Id == tripId);
                        var trip = trips.FirstOrDefault();

                        if (trip != null)
                        {
                            var endUsersByTrip = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.Id == trip.EndUserId);
                            endUser = endUsersByTrip.FirstOrDefault();
                        }
                    }

                    if (endUser == null && (noti.Type.ToString() == "SOSAlert" || noti.Type.ToString() == "EmergencyAlert") && int.TryParse(noti.TargetId, out int sosId))
                    {
                        var sosAlerts = await unitOfWork.GetGenericRepository<SOS_Alert, int>().GetAllAsync(s => s.Id == sosId);
                        var sosAlert = sosAlerts.FirstOrDefault();
                        if (sosAlert != null)
                        {
                            var endUsersBySos = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.Id == sosAlert.EndUser_Id);
                            endUser = endUsersBySos.FirstOrDefault();
                        }
                    }
                }

                var propertyImage = noti.GetType().GetProperty("SenderImage");
                var propertyName = noti.GetType().GetProperty("SenderName");

                if (endUser != null)
                {
                    if (propertyName != null) propertyName.SetValue(noti, endUser.FullName);

                    if (!string.IsNullOrEmpty(endUser.PersonalPhoto))
                    {
                        string photoPath = endUser.PersonalPhoto;
                        if (!photoPath.StartsWith("/") && !photoPath.StartsWith("http"))
                        {
                            photoPath = "/images/EndUsers/" + photoPath;
                        }
                        if (propertyImage != null) propertyImage.SetValue(noti, photoPath);
                        else ViewData[$"NotiImage_{noti.Id}"] = photoPath;
                    }
                    else
                    {
                        if (propertyImage != null) propertyImage.SetValue(noti, string.Empty);
                        ViewData[$"NotiImage_{noti.Id}"] = string.Empty;
                    }
                }
                else
                {
                    if (propertyImage != null) propertyImage.SetValue(noti, string.Empty);
                    ViewData[$"NotiImage_{noti.Id}"] = string.Empty;
                }
            }

            return View(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                await _notificationService.MarkAsReadAsync(id);
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        public async Task<IActionResult> GetUnreadCount()
        {
            int adminId = await GetCurrentAdminIdAsync();
            if (adminId == 0) return Json(0);

            var count = await _notificationService.GetUnreadCountAsync(adminId);
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentNotifications()
        {
            int adminId = await GetCurrentAdminIdAsync();
            if (adminId == 0) return Json(new List<object>());

            var notifications = await _notificationService.GetUserNotificationsAsync(adminId);
            var recentNotificationsList = new List<object>();

            foreach (var n in notifications.Take(5))
            {
                string senderImage = "";
                string senderName = "System User";
                EndUser? endUser = null;

                if (!string.IsNullOrEmpty(n.TargetId))
                {
                    var endUsers = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.ApplicationUserId == n.TargetId);
                    endUser = endUsers.FirstOrDefault();

                    if (endUser == null && int.TryParse(n.TargetId, out int tripId))
                    {
                        var trips = await unitOfWork.GetGenericRepository<Trip, int>().GetAllAsync(t => t.Id == tripId);
                        var trip = trips.FirstOrDefault();

                        if (trip != null)
                        {
                            var endUsersByTrip = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.Id == trip.EndUserId);
                            endUser = endUsersByTrip.FirstOrDefault();
                        }
                    }

                    if (endUser == null && (n.Type.ToString() == "SOSAlert" || n.Type.ToString() == "EmergencyAlert") && int.TryParse(n.TargetId, out int sosId))
                    {
                        var sosAlerts = await unitOfWork.GetGenericRepository<SOS_Alert, int>().GetAllAsync(s => s.Id == sosId);
                        var sosAlert = sosAlerts.FirstOrDefault();
                        if (sosAlert != null)
                        {
                            var endUsersBySos = await unitOfWork.GetGenericRepository<EndUser, int>().GetAllAsync(u => u.Id == sosAlert.EndUser_Id);
                            endUser = endUsersBySos.FirstOrDefault();
                        }
                    }
                }

                if (endUser != null)
                {
                    senderName = endUser.FullName;

                    if (!string.IsNullOrEmpty(endUser.PersonalPhoto))
                    {
                        string photoPath = endUser.PersonalPhoto;
                        if (!photoPath.StartsWith("/") && !photoPath.StartsWith("http"))
                        {
                            photoPath = "/images/EndUsers/" + photoPath;
                        }
                        senderImage = photoPath;
                    }
                }

                recentNotificationsList.Add(new
                {
                    id = n.Id,
                    title = n.Title,
                    content = n.Content,
                    timeAgo = n.TimeAgo,
                    isRead = n.IsRead,
                    targetId = n.TargetId,
                    type = n.Type.ToString(),
                    senderImage = senderImage,
                    senderName = senderName
                });
            }

            return Json(recentNotificationsList);
        }
    }
}
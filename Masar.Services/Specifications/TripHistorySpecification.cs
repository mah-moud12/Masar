using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Shared.Enums;

namespace Masar.Services.Specifications
{
    internal class TripHistorySpecification : BaseSpacification<Trip, int>
    {
        public TripHistorySpecification(int? endUserId = null, int? driverId = null, SortedInfo sortedInfo = SortedInfo.CreatedAtDesc)
            : base(t =>
                (t.Status == TripStatus.Completed || t.Status == TripStatus.Cancelled)
                &&
                (!endUserId.HasValue || t.EndUserId == endUserId.Value)
                &&
                (!driverId.HasValue || t.DriverId == driverId.Value)
            )
        {
            switch (sortedInfo)
            {
                case SortedInfo.CreatedAtAsc:
                    AddOrderByAsc(t => t.CreateAt);
                    break;
                case SortedInfo.CreatedAtDesc:
                    AddOrderByDesc(t => t.CreateAt);
                    break;
                case SortedInfo.NameAsc:
                    AddOrderByAsc(t => t.UpdateAt);
                    break;
                case SortedInfo.NameDesc:
                    AddOrderByDesc(t => t.UpdateAt);
                    break;
            }

            if (endUserId.HasValue)
                AddIncludeExp(t => t.Driver!);

            if (driverId.HasValue)
                AddIncludeExp(t => t.EndUser!);
        }
    }
}
using Masar.Domain.Entities;
using Masar.Domain.Enums;
using Masar.Services.Specifications;

public class AvailableTripsSpecification : BaseSpacification<Trip, int>
{
    public AvailableTripsSpecification()
        : base(t => t.Status == TripStatus.Pending)
    {
        AddOrderByDesc(t => t.CreateAt);
    }
}
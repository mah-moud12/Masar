using AutoMapper;
using AutoMapper.Configuration;
using Masar.Domain.Entities;
using Masar.Shared.BookingModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.MappingProfile
{
    public class MappingTrip :Profile
    {
        public MappingTrip()
        {
            CreateMap<CreateTripDTO,Trip>();

            CreateMap<Trip, TripHistoryDTO>()
                .ForMember(dest => dest.PartnerName, opt =>
                            opt.MapFrom(src => src.Driver != null ? src.Driver.FullName : src.EndUser != null ? src.EndUser.FullName : string.Empty))
                .ForMember(dest => dest.PartnerImageUrl, opt =>
                            opt.MapFrom(src => src.Driver != null ? src.Driver.PersonalPhoto : src.EndUser != null ? src.EndUser.PersonalPhoto : string.Empty))

               .ForMember(dest => dest.StartLocationName, opt => opt.MapFrom(src => GetShortAddress(src.PickupAddress)))
               .ForMember(dest => dest.EndLocationName, opt => opt.MapFrom(src => GetShortAddress(src.DropoffAddress)))
               .ForMember(dest => dest.Fare, opt => opt.MapFrom(src => src.EstimatedPrice.ToString("C")))
               .ForMember(dest => dest.TripTime, opt => opt.MapFrom(src => src.CreatedAt.ToString("hh:mm tt")))
               .ForMember(dest => dest.DateLabel, opt => opt.MapFrom(src => src.CreatedAt.ToString("MMMM dd, yyyy")))
               .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Trip, TripRequestDetailsDTO>()
    .ForMember(dest => dest.TripId,
               opt => opt.MapFrom(src => src.Id))

    .ForMember(dest => dest.PassengerName,
               opt => opt.MapFrom(src => src.EndUser != null ? src.EndUser.FullName : "Unknown"))

    .ForMember(dest => dest.PickupLocation,
               opt => opt.MapFrom(src => src.PickupAddress))
    .ForMember(dest => dest.DropoffLocation,
               opt => opt.MapFrom(src => src.DropoffAddress))

    .ForMember(dest => dest.EstimatedFare,
               opt => opt.MapFrom(src => src.EstimatedPrice))

    .ForMember(dest => dest.MobilityMode,
               opt => opt.MapFrom(src => src.MobilityMode.ToString()));
        }
        private string GetShortAddress(string fullAddress)
        {
            if (string.IsNullOrEmpty(fullAddress))
                return "Unknown Location";

            var parts = fullAddress.Split(new[] { ',', '،' }, StringSplitOptions.RemoveEmptyEntries);

            return parts[0].Trim();
        }
    }
}

using AutoMapper;
using Masar.Domain.Entities;
using Masar.Domain.Enums; // ضفنا دي عشان نقرأ حالة الطلب
using Masar.Shared.UserModel;

namespace Masar.Services.MappingProfile
{
    public class MapperUser : Profile
    {
        public MapperUser()
        {
            // Map from UserDTO -> EndUser
            CreateMap<UserDTO, EndUser>()
                .ForMember(d => d.Addresses, o => o.MapFrom(src => new Address
                {
                    Street = src.Street,
                    City = src.City,
                    Country = src.Country
                }))
                .ForMember(d => d.AccountStatus, o => o.MapFrom(src => src.AccountStatus));

            // Map from EndUser -> UserDTO
            CreateMap<EndUser, UserDTO>()
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.Street : string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.City : string.Empty))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.Country : string.Empty))
                .ForMember(dest => dest.AccountStatus, opt => opt.MapFrom(src => src.AccountStatus))

                .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src =>
                    src.DriverRequests != null
                    ? src.DriverRequests.Where(r => r.Status == TripStatus.Accepted)
                                        .Select(r => r.Driver!.FullName)
                                        .FirstOrDefault() ?? string.Empty
                    : string.Empty));


            CreateMap<EndUser, UserUpdateViewModelDTO>()
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.City : string.Empty))
    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.Street : string.Empty))
    .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Addresses != null ? src.Addresses.Country : string.Empty))

    .ForMember(dest => dest.EmergancyContact, opt => opt.MapFrom(src =>
        src.User_Emergancies != null && src.User_Emergancies.Any()
        ? src.User_Emergancies.FirstOrDefault()!.EmergencyContact.Phone
        : string.Empty))

    .ReverseMap()
    .ForPath(dest => dest.Addresses.City, opt => opt.MapFrom(src => src.City))
    .ForPath(dest => dest.Addresses.Street, opt => opt.MapFrom(src => src.Street))
    .ForPath(dest => dest.Addresses.Country, opt => opt.MapFrom(src => src.Country));


            CreateMap<CreateEndUserDTO, EndUser>()
                .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => new Address
                {
                    Street = src.Street,
                    City = src.City,
                    Country = src.Country
                }))
               .ForMember(dest => dest.ApplicationUserId, opt => opt.Ignore());
        }
    }
}
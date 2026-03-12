using AutoMapper;
using Masar.Domain.Entities;
using Masar.Shared.UserModel;
using System.Xml.Serialization;

namespace Masar.Services.MappingProfile
{
    public class MapperUser : Profile
    {
        public MapperUser()
        {
            // Map from UserDTO -> EndUser
            CreateMap<UserDTO, EndUser>()
                // Do not map driver relationship when creating/updating EndUser from UserDTO to avoid creating incomplete Driver entities
                .ForMember(d => d.Driver_EndUser, o => o.Ignore())
                // Map the flat address fields on UserDTO into the Addresses object on EndUser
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
                .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src => src.Driver_EndUser!.Driver!.FullName ?? string.Empty));
              
                

            CreateMap<EndUser, UserUpdateViewModelDTO>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Addresses.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Addresses.Street))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Addresses.Country))
                .ForMember(dest => dest.EmergancyContact, opt => opt.MapFrom(src => src.User_Emergancies.Select(x => x.EmergencyContact.Phone)))
                .ReverseMap();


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
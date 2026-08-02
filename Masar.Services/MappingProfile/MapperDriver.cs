using AutoMapper;
using Masar.Domain.Entities;
using Masar.Shared.DriverModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.MappingProfile
{
    public class MapperDriver : Profile
    {
        public MapperDriver()
        {
            CreateMap<Driver, DriverDTO>().ForMember(dest => dest.City, opt =>
            {
                opt.MapFrom(src => src.Addresses.City);
            }).ReverseMap().ForPath(src => src.Addresses.City, opt => opt.MapFrom(dest => dest.City)); 
       
            //CreateMap<IEnumerable<DriverDTO>, IEnumerable<Driver>>().ForMember(dest => dest.Select(d=>d.Addresses.City), opt =>
            //{
            //    opt.MapFrom(src => src.Select(s=> s.City));
            //});

            CreateMap<Driver, DriverUpdateViewModelDTO>().ForMember(dest => dest.City, opt =>
            {
                opt.MapFrom(src => src.Addresses.City);
            }).ReverseMap().ForPath(src => src.Addresses.City, opt => opt.MapFrom(dest => dest.City));

            CreateMap<CreateDriverDTO, Driver>()
                .ForMember(dest => dest.Addresses, opt => opt.MapFrom(src => new Address()
                {
                    City = src.City,
                    Country = src.Country,
                    Street = src.Street
                }));
            CreateMap<UpdateVehicleDetailsDTO, Driver>();
        }
    }
}

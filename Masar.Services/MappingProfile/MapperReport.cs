using AutoMapper;
using Masar.Domain.Entities;
using Masar.Shared.Enums;
using Masar.Shared.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.MappingProfile
{
    public class MapperReport:Profile  
    {
        public MapperReport()
        {
            CreateMap<Report, ReportDTO>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.ReportStatus));
            CreateMap<Domain.Enums.ReportStatus, ReportStatus>();
            CreateMap<Domain.Enums.SeverityLevel, SeverityLevel>();

            CreateMap<ReportCreateDTO, Report>()
                .ForMember(dest => dest.SeverityLevel, opt => opt.MapFrom(src =>src.SeverityLevel));

            CreateMap<Report, ReportUpdateDTO>()
                .ForMember(dest => dest.Status, opt=>opt.MapFrom(src=>src.ReportStatus));
             
        }
    }
}

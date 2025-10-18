using AutoMapper;
using Domain.Models;
using Domain.Models.Bank.Core.Entities;
using Shared.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.MappingProfiles
{
    public class ApplicationMappingProfile : Profile
    {
        public ApplicationMappingProfile()
        {
            // ===== Customer =====
            CreateMap<Customer, CustomerDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.AppUser.UserName));
            CreateMap<CustomerDto, Customer>()
                .ForMember(dest => dest.AppUser, opt => opt.Ignore());

            // ===== Employee =====
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.AppUser.UserName))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name));
            CreateMap<EmployeeDto, Employee>()
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.Branch, opt => opt.Ignore());

            // ===== Appointment =====
      

          

            // ===== Auth =====
            CreateMap<AppUser, AuthResponseDto>();
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());


            CreateMap<AppointmentDto, Appointment>()
            .ForMember(dest => dest.Customer, opt => opt.Ignore()) // կարգավորես Book մեթոդում
            .ForMember(dest => dest.Employee, opt => opt.Ignore())
            .ReverseMap();// employee optional


            CreateMap<Appointment, AppointmentResponseDto>()
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Customer.AppUser.Id))
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.AppUser.Id : (int?)null));

          
        }
    }
}

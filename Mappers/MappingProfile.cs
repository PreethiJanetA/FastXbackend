using AutoMapper;
using FastxWebApi.Models;
using FastxWebApi.Models.DTOs;
using System.Text;

namespace FastxWebApi.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDTO>();
            CreateMap<UpdateUserDTO, User>();
            CreateMap<Seat, SeatDTO>().ReverseMap();
            CreateMap<BusRoute, RouteDTO>();
            CreateMap<RouteDTO,BusRoute>();
            CreateMap<Refund, RefundDTO>().ReverseMap();
            CreateMap<Payment, PaymentDisplayDTO>();       
            CreateMap<PaymentDTO, Payment>();
            CreateMap<Bus, BusDTO>().ReverseMap();
            CreateMap<BookingRequestDTO, Booking>();
            CreateMap<Booking, BookingResponseDTO>();
            CreateMap<User, RegisterUserResponseDTO>().ReverseMap();

            //// Add this line to explicitly tell AutoMapper to ignore RoleId
            //CreateMap<RegisterUserRequestDTO, User>()
            //    .ForMember(dest => dest.RoleId, opt => opt.Ignore());

            // Register user mapping (string -> byte[] for password,
            CreateMap<RegisterUserRequestDTO, User>()
                .ForMember(dest => dest.Password,
                    opt => opt.MapFrom(src => Encoding.UTF8.GetBytes(src.Password ?? string.Empty)));

            // Response DTO mapping
            CreateMap<User, RegisterUserResponseDTO>()
                .ForMember(dest => dest.Password,
                    opt => opt.MapFrom(src => Encoding.UTF8.GetString(src.Password ?? Array.Empty<byte>())));

            CreateMap<BusRoute, RouteDTO>()
                .ForMember(dest => dest.Origin, opt => opt.MapFrom(src => src.Origin)) // typo fix
                .ForMember(dest => dest.DepartureTime, opt => opt.MapFrom(src => src.DepartureTime.TimeOfDay))
                .ForMember(dest => dest.ArrivalTime, opt => opt.MapFrom(src => src.ArrivalTime.TimeOfDay))
                .ForMember(dest => dest.TravelDate, opt => opt.MapFrom(src => src.DepartureTime.Date))
                .ForMember(dest => dest.BusId, opt => opt.MapFrom(src => src.BusId))
                .ForMember(dest => dest.BusName, opt => opt.MapFrom(src => src.Bus.BusName))
                .ForMember(dest => dest.BusType, opt => opt.MapFrom(src => src.Bus.BusType))
                .ForMember(dest => dest.Amenities, opt => opt.MapFrom(src => src.Bus.Amenities))
                .ForMember(dest => dest.TotalSeats, opt => opt.MapFrom(src => src.Bus.TotalSeats));

            CreateMap<RouteDTO, BusRoute>()
                .ForMember(dest => dest.Origin, opt => opt.MapFrom(src => src.Origin))
                .ForMember(dest => dest.DepartureTime, opt => opt.MapFrom(src => src.TravelDate + src.DepartureTime))
                .ForMember(dest => dest.ArrivalTime, opt => opt.MapFrom(src => src.TravelDate + src.ArrivalTime))
                .ForMember(dest => dest.Bus, opt => opt.Ignore())
                .ForMember(dest => dest.Seats, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore());
        }

    }
    }

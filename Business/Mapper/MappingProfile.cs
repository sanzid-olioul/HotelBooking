using AutoMapper;
using DataAccess.Data;
using Models;

namespace Business.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<HotelRoomDTO, HotelRoom>()
                .ForMember(dest => dest.ReviewRatings, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore())
                .ForMember(dest => dest.HotelRoomImages, opt => opt.Ignore())
                .ForMember(dest => dest.RoomAmenities, opt => opt.Ignore())
                .ForMember(dest => dest.RoomServices, opt => opt.Ignore());

            CreateMap<HotelRoom, HotelRoomDTO>();

            CreateMap<HotelRoomImage, HotelRoomImageDTO>().ReverseMap();
            CreateMap<HotelAmenity, HotelAmenityDTO>().ReverseMap();

            // Service mappings
            CreateMap<HotelService, HotelServiceDTO>().ReverseMap();
            CreateMap<RoomService, RoomServiceDTO>()
                .ForMember(dest => dest.ChargeType,
                    opt => opt.MapFrom(src => src.ChargeType.ToString()));

            CreateMap<RoomServiceDTO, RoomService>()
                .ForMember(dest => dest.ChargeType,
                    opt => opt.MapFrom(src => ParseRoomServiceChargeType(src.ChargeType)));

            CreateMap<BookingService, BookingServiceDTO>().ReverseMap();
            CreateMap<ReviewRating, ReviewRatingDTO>().ReverseMap();

            CreateMap<TestimonialDTO, Testimonial>().ReverseMap();
            CreateMap<NewsletterSubscriptionDTO, NewsletterSubscription>().ReverseMap();
            CreateMap<SiteSettingsDTO, SiteSettings>().ReverseMap();


            CreateMap<BookingDTO, Booking>()
                .ForMember(dest => dest.Status,
                           opt => opt.MapFrom(src => ParseBookingStatus(src.Status)))
                .ForMember(dest => dest.HotelRoom, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.ReviewRatings, opt => opt.Ignore())
                .ForMember(dest => dest.BookingServices,
                           opt => opt.MapFrom(src => src.SelectedServices))
                .ForMember(dest => dest.NumberOfNights, opt => opt.Ignore());


            CreateMap<Booking, BookingDTO>()
                .ForMember(dest => dest.Status,
                           opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.UserId,
                           opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.UserName : src.GuestName))
                .ForMember(dest => dest.UserEmail,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Email : src.GuestEmail))
                .ForMember(dest => dest.Room,
                           opt => opt.MapFrom(src => src.HotelRoom))
                .ForMember(dest => dest.SelectedServices,
                           opt => opt.MapFrom(src => src.BookingServices));
        }

        private static BookingStatus ParseBookingStatus(string status)
        {
            if (Enum.TryParse<BookingStatus>(status, true, out var parsedStatus))
            {
                return parsedStatus;
            }

            return BookingStatus.Confirmed;
        }

        private static RoomServiceChargeType ParseRoomServiceChargeType(string? chargeType)
        {
            if (Enum.TryParse<RoomServiceChargeType>(chargeType, true, out var parsedType))
            {
                return parsedType;
            }

            return RoomServiceChargeType.PaidOptional;
        }
    }
}

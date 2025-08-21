using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Models.DTOs.AccountDTOs;
using Models.DTOs.BookingDTOs;
using Models.DTOs.DashboardDTOs;
using Models.DTOs.DestinationDTOs;
using Models.DTOs.HotelsDTOs;
using Models.DTOs.ReviewsDTOs;
using Models.DTOs.RoomsDTOs;
using Models.DTOs.TourGuideDTOs;
using Models.DTOs.TourPackagesDTOs;
using Models.Entities;

namespace Utility.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // RegisterTouristDto to ApplicationUser
            CreateMap<RegisterTouristDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => (src.FirstName + src.LastName).ToLower()));

            // RegisterTourGuideDto to ApplicationUser
            CreateMap<RegisterTourGuideDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src=>src.GuideName));

            // RegisterTourGuideDto to TourGuide
            CreateMap<RegisterTourGuideDto, TourGuide>()
                .ForMember(dest => dest.GuideID, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserID, opt => opt.Ignore()); // Set after user creation

            // RegisterHotelDto to ApplicationUser
            CreateMap<RegisterHotelDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => (src.FirstName+src.LastName).ToLower()));

            // RegisterHotelDto to Hotel
            CreateMap<RegisterHotelDto, Hotel>()
                .ForMember(dest => dest.HotelID, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserID, opt => opt.Ignore()); // Set after user creation

            // RegisterTourismCompanyDto to ApplicationUser
            CreateMap<RegisterTourismCompanyDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => (src.FirstName + src.LastName).ToLower()));

            // RegisterTourismCompanyDto to TourismCompany
            CreateMap<RegisterTourismCompanyDto, TourismCompany>()
                .ForMember(dest => dest.CompanyID, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserID, opt => opt.Ignore()); // Set after user creation

            // RegisterAdminDto to ApplicationUser
            CreateMap<RegisterAdminDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => (src.FirstName + src.LastName).ToLower()));
            // Booking mappings
            CreateMap<Booking, BookingResponseDto>();

            //TourPackage MAPINGS
            CreateMap<TourPackage, TourPackageResponseDto>()
                .ForMember(dest => dest.PackageId, opt => opt.MapFrom(src => src.PackageID))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyID))
                .ForMember(dest => dest.CompanyName, opt => opt.Ignore()) // Set manually in service
                .ForMember(dest => dest.Destinations, opt => opt.Ignore()) // Set manually in service
                .ForMember(dest => dest.PhotoUrls, opt => opt.MapFrom(src => src.Photos.Select(p => p.Url).ToList()));
            CreateMap<CreateTourPackageDto, TourPackage>()
                .ForMember(dest => dest.Photos, opt => opt.Ignore()); ;
            CreateMap<UpdateTourPackageDto, TourPackage>()
                .ForMember(dest => dest.Photos, opt => opt.Ignore());

            //Detnation MAPINGS
            CreateMap<Destination, DestinationResponseDto>();
            CreateMap<CreateDestinationDto, Destination>();
            CreateMap<UpdateDestinationDto, Destination>();

            // Room mappings
            CreateMap<Room, RoomResponseDto>()
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomID))
                .ForMember(dest => dest.HotelId, opt => opt.MapFrom(src => src.HotelID))
                .ForMember(dest => dest.HotelName, opt => opt.Ignore()) // Set manually in service
                .ForMember(dest => dest.PhotoUrls, opt => opt.MapFrom(src => src.Photos.Select(p => p.Url).ToList()));

            CreateMap<CreateRoomDto, Room>()
                .ForMember(dest => dest.Photos, opt => opt.Ignore()); // Ignore Photos mapping

            CreateMap<UpdateRoomDto, Room>()
                .ForMember(dest => dest.Photos, opt => opt.Ignore()); 

            //Hotel MAPINGS
            CreateMap<CreateHotelDto, Hotel>();
            CreateMap<Hotel, HotelResponseDto>()
                .ForMember(dest => dest.PhotoUrls, opt => opt.MapFrom(src => src.Photos.Select(p => p.Url).ToList()));
                
            CreateMap<UpdateHotelDto, Hotel>();
           
            // TourGuide mappings
            CreateMap<TourGuide, TourGuideResponseDto>()
                .ForMember(dest => dest.PhotoUrls, opt => opt.MapFrom(src => src.Photos.Select(p => p.Url).ToList()));
            CreateMap<UpdateTourGuideDto, TourGuide>();

            // Reviews MAPINGS
            CreateMap<Review, ReviewResponseDto>()
                 .ForMember(dest => dest.ReviewId, opt => opt.MapFrom(src => src.ReviewID))
                 .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserID))
                 .ForMember(dest => dest.HotelId, opt => opt.MapFrom(src => src.HotelID))
                 .ForMember(dest => dest.PackageId, opt => opt.MapFrom(src => src.PackageID))
                 .ForMember(dest => dest.GuideId, opt => opt.MapFrom(src => src.GuideID));
            CreateMap<CreateHotelReviewDto, Review>();
            CreateMap<CreatePackageReviewDto, Review>();
            CreateMap<CreateGuideReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();

            // Dashboard mappings
            CreateMap<ApplicationUser, UpdateProfileDto>()
                           .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                           .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                           .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));
            CreateMap<UpdateProfileDto, ApplicationUser>();
        }
    }
}

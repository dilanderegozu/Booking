using HotelCore.DtoLayer.BookingDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelCore.BusinessLayer.Abstract
{
    public interface IHotelService
    {
        Task<string?> GetDestinationIdAsync(string cityName);       
        Task<HotelListResultDto> SearchHotelsAsync(HotelSearchDto criteria);
        Task<HotelDetailDto> GetHotelDetailAsync(int hotelId, string checkIn, string checkOut, int adults);
        Task<List<HotelReviewDto>> GetHotelReviewsAsync(int hotelId);
        Task<List<string>> GetHotelPhotosAsync(int hotelId);
        Task<string> GetHotelDescriptionAsync(int hotelId);

    }
}

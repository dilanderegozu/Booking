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
        Task<HotelDetailDto> GetHotelDetailAsync(int hotelId);
        Task<List<HotelReviewDto>> GetHotelReviewsAsync(int hotelId);
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace HotelCore.DtoLayer.BookingDtos
{
   
    public class HotelSearchDto
    {
        [Required(ErrorMessage = "Lütfen bir rota seçin.")]
        public string Destination { get; set; } = string.Empty;

      
        public string? DestId { get; set; }

      
        [DataType(DataType.Date)]
        public DateOnly? CheckIn { get; set; }

      
        [DataType(DataType.Date)]
        public DateOnly? CheckOut { get; set; }

   
        public int Adults { get; set; } = 2;
        public int Children { get; set; } = 0;


        public int Rooms { get; set; } = 2;
    }
    public class HotelDetailDto
    {
        // İçini, getHotelDetails endpoint'inin gerçek JSON'unu görünce dolduracağız
    }

    public class HotelReviewDto
    {
        // İçini, getHotelReviews endpoint'inin gerçek JSON'unu görünce dolduracağız
    }
   
}
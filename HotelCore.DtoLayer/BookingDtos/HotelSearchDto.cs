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


    public class HotelReviewDto
    {
        public string Title { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Pros { get; set; } = string.Empty;
        public string Cons { get; set; } = string.Empty;
        public double Score { get; set; }
        public DateTime Date { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string ReviewerType { get; set; } = string.Empty;
    }

}

namespace HotelCore.DtoLayer.BookingDtos
{
    public class HotelDetailPageViewModel
    {
        public HotelDetailDto Detail { get; set; } = new();
        public List<HotelReviewDto> Reviews { get; set; } = new();
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public int Adults { get; set; } = 2;
    }
}
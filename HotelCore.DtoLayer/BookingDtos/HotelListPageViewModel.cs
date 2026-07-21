
namespace HotelCore.DtoLayer.BookingDtos
{
    public class HotelListPageViewModel
    {
        public HotelSearchDto SearchCriteria { get; set; } = new();
        public HotelListResultDto Results { get; set; } = new();
    }
}
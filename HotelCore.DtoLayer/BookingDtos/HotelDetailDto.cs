namespace HotelCore.DtoLayer.BookingDtos
{
    public class HotelDetailDto
    {
        public int HotelId { get; set; }
        public string About { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double ReviewScore { get; set; }
        public string ReviewScoreWord { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public int StarRating { get; set; }
        public string CheckInFrom { get; set; } = string.Empty;
        public string CheckOutUntil { get; set; } = string.Empty;
        public PriceDto Price { get; set; } = new();
        public string BookingUrl { get; set; } = string.Empty;
        public List<string> Photos { get; set; } = new();
        public List<HotelFacilityDto> Facilities { get; set; } = new();

        public string FullAddress => $"{Address}, {City}";
    }

    public class HotelFacilityDto
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }
}
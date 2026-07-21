using Newtonsoft.Json;

namespace HotelCore.DtoLayer.External
{
    public class BookingHotelDetailResponse
    {
        [JsonProperty("status")] public bool Status { get; set; }
        [JsonProperty("data")] public BookingHotelDetailData? Data { get; set; }
    }

    public class BookingHotelDetailData
    {
        [JsonProperty("hotel_id")] public int HotelId { get; set; }
        [JsonProperty("hotel_name")] public string? HotelName { get; set; }
        [JsonProperty("url")] public string? Url { get; set; }
        [JsonProperty("review_nr")] public int ReviewCount { get; set; }
        [JsonProperty("latitude")] public double Latitude { get; set; }
        [JsonProperty("longitude")] public double Longitude { get; set; }
        [JsonProperty("address")] public string? Address { get; set; }
        [JsonProperty("city")] public string? City { get; set; }
        [JsonProperty("district")] public string? District { get; set; }
        [JsonProperty("countrycode")] public string? CountryCode { get; set; }
        [JsonProperty("product_price_breakdown")] public BookingPriceBreakdownDetail? ProductPriceBreakdown { get; set; }
        [JsonProperty("facilities_block")] public BookingFacilitiesBlock? FacilitiesBlock { get; set; }
        [JsonProperty("rawData")] public BookingRawData? RawData { get; set; }
    }

    public class BookingPriceBreakdownDetail
    {
        [JsonProperty("gross_amount_per_night")] public BookingMoneyDetail? GrossAmountPerNight { get; set; }
    }

    public class BookingMoneyDetail
    {
        [JsonProperty("value")] public double Value { get; set; }
        [JsonProperty("currency")] public string Currency { get; set; } = "USD";
    }

    public class BookingFacilitiesBlock
    {
        [JsonProperty("name")] public string? Name { get; set; }
        [JsonProperty("facilities")] public List<BookingFacilityItem> Facilities { get; set; } = new();
    }

    public class BookingFacilityItem
    {
        [JsonProperty("name")] public string? Name { get; set; }
        [JsonProperty("icon")] public string? Icon { get; set; }
    }

    public class BookingRawData
    {
        [JsonProperty("reviewScore")] public double ReviewScore { get; set; }
        [JsonProperty("reviewScoreWord")] public string? ReviewScoreWord { get; set; }
        [JsonProperty("propertyClass")] public int PropertyClass { get; set; }
        [JsonProperty("photoUrls")] public List<string>? PhotoUrls { get; set; }
        [JsonProperty("checkin")] public BookingCheckTime? Checkin { get; set; }
        [JsonProperty("checkout")] public BookingCheckTime? Checkout { get; set; }
    }

    public class BookingCheckTime
    {
        [JsonProperty("fromTime")] public string? FromTime { get; set; }
        [JsonProperty("untilTime")] public string? UntilTime { get; set; }
    }
}
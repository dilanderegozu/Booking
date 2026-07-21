
using Newtonsoft.Json;

namespace HotelCore.DtoLayer.External
{
    public class BookingHotelPhotosResponse
    {
        [JsonProperty("status")] public bool Status { get; set; }
        [JsonProperty("data")] public List<BookingPhotoItem> Data { get; set; } = new();
    }

    public class BookingPhotoItem
    {
        [JsonProperty("id")] public long Id { get; set; }
        [JsonProperty("url")] public string Url { get; set; } = string.Empty;
    }
}
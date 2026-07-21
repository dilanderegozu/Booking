using Newtonsoft.Json;

namespace HotelCore.DtoLayer.External
{
    public class BookingHotelDescriptionResponse
    {
        [JsonProperty("status")] public bool Status { get; set; }
        [JsonProperty("data")] public List<BookingDescriptionItem> Data { get; set; } = new();
    }

    public class BookingDescriptionItem
    {
        [JsonProperty("descriptiontype_id")] public int DescriptionTypeId { get; set; }
        [JsonProperty("description")] public string? Description { get; set; }
    }
}
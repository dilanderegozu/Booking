using Newtonsoft.Json;

namespace HotelCore.DtoLayer.External
{
    public class BookingHotelReviewsResponse
    {
        [JsonProperty("status")] public bool Status { get; set; }
        [JsonProperty("data")] public BookingReviewsData? Data { get; set; }
    }

    public class BookingReviewsData
    {
        [JsonProperty("count")] public int Count { get; set; }
        [JsonProperty("result")] public List<BookingReviewItem> Result { get; set; } = new();
    }

    public class BookingReviewItem
    {
        [JsonProperty("review_id")] public long ReviewId { get; set; }
        [JsonProperty("date")] public string? Date { get; set; }
        [JsonProperty("title")] public string? Title { get; set; }
        [JsonProperty("pros")] public string? Pros { get; set; }
        [JsonProperty("cons")] public string? Cons { get; set; }
        [JsonProperty("average_score")] public double AverageScore { get; set; }
        [JsonProperty("author")] public BookingReviewAuthor? Author { get; set; }
    }

    public class BookingReviewAuthor
    {
        [JsonProperty("name")] public string? Name { get; set; }
        [JsonProperty("type_string")] public string? TypeString { get; set; }
        [JsonProperty("countrycode")] public string? CountryCode { get; set; }
        [JsonProperty("avatar")] public string? Avatar { get; set; }
    }
}
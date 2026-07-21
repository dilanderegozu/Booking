using System.Collections.Generic;

namespace HotelCore.DtoLayer.BookingDtos
{
    public class HotelListResultDto
    {
        public List<HotelListItemDto> Hotels { get; set; } = new();
        public int TotalResults { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public int TotalPages => (int)Math.Ceiling((double)TotalResults / PageSize);
    }

    public class HotelListItemDto
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string CountryName { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public int StarRating { get; set; }
        public double ReviewScore { get; set; }
        public string ReviewScoreWord { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public PriceDto Price { get; set; } = new();
        public string ThumbnailUrl { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string RatingLabel => $"{ReviewScore:0.0} · {ReviewScoreWord}";

    }

    public class PriceDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";

        /// <summary>Varsa indirim öncesi fiyat (strikethroughPrice). Yoksa null.</summary>
        public decimal? OriginalAmount { get; set; }

        public bool HasDiscount => OriginalAmount.HasValue && OriginalAmount > Amount;

        /// <summary>Görüntüleme için hazır string, ör. "12.011 USD".</summary>
        public string Formatted => $"{Amount:N0} {Currency}";
    }

}
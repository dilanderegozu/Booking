using System;
using System.Collections.Generic;
using System.Text;

namespace HotelCore.DtoLayer.External
{
    public class BookingHotelSearchResponse
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public BookingSearchData? Data { get; set; }
    }

    public class BookingSearchData
    {
        public List<BookingHotelEntry> Hotels { get; set; } = new();
    }

    public class BookingHotelEntry
    {
        public BookingHotelProperty? Property { get; set; }
    }

    public class BookingHotelProperty
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? WishlistName { get; set; }
        public string? CountryCode { get; set; }
        public int PropertyClass { get; set; }
        public double ReviewScore { get; set; }
        public string? ReviewScoreWord { get; set; }
        public int ReviewCount { get; set; }
        public string[]? PhotoUrls { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public BookingPriceBreakdown? PriceBreakdown { get; set; }
    }

    public class BookingPriceBreakdown
    {
        public BookingMoney? GrossPrice { get; set; }
        public BookingMoney? StrikethroughPrice { get; set; }
    }

    public class BookingMoney
    {
        public double Value { get; set; }
        public string Currency { get; set; } = "USD";
    }
}
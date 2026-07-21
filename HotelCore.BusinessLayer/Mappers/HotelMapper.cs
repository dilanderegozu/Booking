using HotelCore.DtoLayer.BookingDtos;
using HotelCore.DtoLayer.External;

namespace HotelCoreRapid.BusinessLayer.Concrete
{
    public static class HotelMapper
    {
        public static HotelListResultDto ToResultDto(BookingHotelSearchResponse raw)
        {
            var hotels = raw.Data?.Hotels ?? new List<BookingHotelEntry>();

            return new HotelListResultDto
            {
                Hotels = hotels
                    .Where(h => h.Property != null)
                    .Select(ToListItemDto)
                    .ToList(),
                TotalResults = hotels.Count
            };
        }

        private static HotelListItemDto ToListItemDto(BookingHotelEntry entry)
        {
            var p = entry.Property!;

            return new HotelListItemDto
            {
                HotelId = p.Id,
                Name = p.Name ?? string.Empty,
                City = p.WishlistName ?? string.Empty,
                CountryCode = p.CountryCode ?? string.Empty,
                StarRating = p.PropertyClass,
                ReviewScore = p.ReviewScore,
                ReviewScoreWord = p.ReviewScoreWord ?? string.Empty,
                ReviewCount = p.ReviewCount,
                ThumbnailUrl = p.PhotoUrls?.FirstOrDefault() ?? string.Empty,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                Price = new PriceDto
                {
                    Amount = (decimal)(p.PriceBreakdown?.GrossPrice?.Value ?? 0),
                    Currency = p.PriceBreakdown?.GrossPrice?.Currency ?? "USD",
                    OriginalAmount = p.PriceBreakdown?.StrikethroughPrice != null
                        ? (decimal)p.PriceBreakdown.StrikethroughPrice.Value
                        : null
                }
            };
        }
    }
}
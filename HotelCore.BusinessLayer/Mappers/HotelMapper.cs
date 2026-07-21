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
        public static HotelDetailDto ToDetailDto(BookingHotelDetailResponse raw)
{
    var d = raw.Data;
    if (d == null) return new HotelDetailDto();

    var photos = new List<string>();
    if (d.RawData?.PhotoUrls != null)
        photos.AddRange(d.RawData.PhotoUrls);

    return new HotelDetailDto
    {
        HotelId = d.HotelId,
        Name = d.HotelName ?? string.Empty,
        Address = d.Address ?? string.Empty,
        City = d.City ?? string.Empty,
        District = d.District ?? string.Empty,
        CountryName = CountryHelper.GetCountryName(d.CountryCode),
        Latitude = d.Latitude,
        Longitude = d.Longitude,
        ReviewScore = d.RawData?.ReviewScore ?? 0,
        ReviewScoreWord = d.RawData?.ReviewScoreWord ?? string.Empty,
        ReviewCount = d.ReviewCount,
        StarRating = d.RawData?.PropertyClass ?? 0,
        CheckInFrom = d.RawData?.Checkin?.FromTime ?? string.Empty,
        CheckOutUntil = d.RawData?.Checkout?.UntilTime ?? string.Empty,
        Price = new PriceDto
        {
            Amount = (decimal)(d.ProductPriceBreakdown?.GrossAmountPerNight?.Value ?? 0),
            Currency = d.ProductPriceBreakdown?.GrossAmountPerNight?.Currency ?? "USD"
        },
        BookingUrl = d.Url ?? string.Empty,
        Photos = photos,
        Facilities = d.FacilitiesBlock?.Facilities
            .Select(f => new HotelFacilityDto { Name = f.Name ?? string.Empty, Icon = f.Icon ?? string.Empty })
            .ToList() ?? new List<HotelFacilityDto>()
                 };
            }
        public static List<HotelReviewDto> ToReviewDtos(BookingHotelReviewsResponse raw)
        {
            var items = raw.Data?.Result ?? new List<BookingReviewItem>();

            return items.Select(r => new HotelReviewDto
            {
                Title = r.Title ?? string.Empty,
                Pros = r.Pros ?? string.Empty,
                Cons = r.Cons ?? string.Empty,
                Score = r.AverageScore,
                Date = DateTime.TryParse(r.Date, out var d) ? d : DateTime.MinValue,
                ReviewerName = r.Author?.Name ?? "Misafir",
                ReviewerType = r.Author?.TypeString ?? string.Empty
            }).ToList();
        }
        public static string ExtractAboutText(BookingHotelDescriptionResponse raw)
        {
        
            var main = raw.Data.FirstOrDefault(d => d.DescriptionTypeId == 6);
            return main?.Description ?? string.Empty;
        }
    }
}
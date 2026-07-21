using HotelCore.BusinessLayer.Abstract;
using HotelCore.DtoLayer.BookingDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HotelCore.WebUI.Controllers
{
    public class BookingController : Controller
    {
        private readonly IHotelService _hotelService;

        public BookingController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
      HotelSearchDto searchCriteria,
      int page = 1,
      int? minPrice = null,
      int? maxPrice = null,
      List<int>? stars = null,
      int? minScore = null,
      string? sortBy = null)
        {
            if (string.IsNullOrWhiteSpace(searchCriteria.Destination))
            {
                return View(new HotelListPageViewModel { SearchCriteria = searchCriteria });
            }

            if (string.IsNullOrWhiteSpace(searchCriteria.DestId))
            {
                searchCriteria.DestId = await _hotelService.GetDestinationIdAsync(searchCriteria.Destination);
            }

            var allResults = await _hotelService.SearchHotelsAsync(searchCriteria);

            // --- FİLTRELEME ---
            var filtered = allResults.Hotels.AsEnumerable();

            if (minPrice.HasValue)
                filtered = filtered.Where(h => h.Price.Amount >= minPrice.Value);

            if (maxPrice.HasValue)
                filtered = filtered.Where(h => h.Price.Amount <= maxPrice.Value);

            if (stars != null && stars.Any())
                filtered = filtered.Where(h => stars.Contains(h.StarRating));

            if (minScore.HasValue)
                filtered = filtered.Where(h => h.ReviewScore >= minScore.Value);

            // --- SIRALAMA ---
            filtered = sortBy switch
            {
                "price_asc" => filtered.OrderBy(h => h.Price.Amount),
                "price_desc" => filtered.OrderByDescending(h => h.Price.Amount),
                "rating" => filtered.OrderByDescending(h => h.ReviewScore),
                _ => filtered
            };

            var filteredList = filtered.ToList();

            // --- SAYFALAMA (filtrelenmiş listeye göre) ---
            const int pageSize = 6;
            var pagedHotels = filteredList.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var pagedResult = new HotelListResultDto
            {
                Hotels = pagedHotels,
                TotalResults = filteredList.Count,   // dikkat: artık filtrelenmiş toplam
                CurrentPage = page,
                PageSize = pageSize
            };

            return View(new HotelListPageViewModel
            {
                SearchCriteria = searchCriteria,
                Results = pagedResult
            });
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id, string? checkIn, string? checkOut, int adults = 2)
        {
            var ci = checkIn ?? DateTime.Today.ToString("yyyy-MM-dd");
            var co = checkOut ?? DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

            var detail = await _hotelService.GetHotelDetailAsync(id, ci, co, adults);
            var reviews = await _hotelService.GetHotelReviewsAsync(id);
            var photos = await _hotelService.GetHotelPhotosAsync(id);
            if (photos.Any())
                detail.Photos = photos;

            var about = await _hotelService.GetHotelDescriptionAsync(id);
            if (!string.IsNullOrWhiteSpace(about))
                detail.About = about;
            var viewModel = new HotelDetailPageViewModel
            {
                Detail = detail,
                Reviews = reviews,
                CheckIn = ci,
                CheckOut = co,
                Adults = adults
            };

            return View(viewModel);
        }
    }
}
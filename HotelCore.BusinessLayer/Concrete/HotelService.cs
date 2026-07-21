using HotelCore.BusinessLayer.Abstract;
using HotelCore.DtoLayer.BookingDtos;
using HotelCore.DtoLayer.External;
using Newtonsoft.Json;

namespace HotelCoreRapid.BusinessLayer.Concrete
{
    public class HotelService : IHotelService
    {
        private readonly HttpClient _httpClient;
        private const string Host = "booking-com15.p.rapidapi.com";

        public HotelService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> GetDestinationIdAsync(string cityName)
        {
            var url = $"https://{Host}/api/v1/hotels/searchDestination?query={Uri.EscapeDataString(cityName)}";
            var json = await _httpClient.GetStringAsync(url);

            dynamic parsed = JsonConvert.DeserializeObject(json)!;
            return parsed?.data?[0]?.dest_id?.ToString();
        }

        public async Task<HotelListResultDto> SearchHotelsAsync(HotelSearchDto criteria)
        {
            var url = $"https://{Host}/api/v1/hotels/searchHotels" +
                      $"?dest_id={criteria.DestId}" +
                      $"&search_type=CITY" +
                      $"&arrival_date={criteria.CheckIn:yyyy-MM-dd}" +
                      $"&departure_date={criteria.CheckOut:yyyy-MM-dd}" +
                      $"&adults={criteria.Adults}" +
                      $"&room_qty={criteria.Rooms}" +
                      $"&currency_code=USD" +
                      $"&languagecode=tr";

            var json = await _httpClient.GetStringAsync(url);
            var raw = JsonConvert.DeserializeObject<BookingHotelSearchResponse>(json);

            if (raw?.Data == null)
                return new HotelListResultDto();

            return HotelMapper.ToResultDto(raw);
        }

        public async Task<HotelDetailDto> GetHotelDetailAsync(int hotelId, string checkIn, string checkOut, int adults)
        {
            var url = $"https://{Host}/api/v1/hotels/getHotelDetails" +
                      $"?hotel_id={hotelId}" +
                      $"&arrival_date={checkIn}" +
                      $"&departure_date={checkOut}" +
                      $"&adults={adults}" +
                      $"&currency_code=USD" +
                      $"&languagecode=en-us";

            var json = await _httpClient.GetStringAsync(url);
            var raw = JsonConvert.DeserializeObject<BookingHotelDetailResponse>(json);

            if (raw?.Data == null)
                return new HotelDetailDto();

            return HotelMapper.ToDetailDto(raw);
        }

        public async Task<List<HotelReviewDto>> GetHotelReviewsAsync(int hotelId)
        {
            var url = $"https://{Host}/api/v1/hotels/getHotelReviews?hotel_id={hotelId}&languagecode=en-us&sort_option_id=sort_most_relevant";
            var json = await _httpClient.GetStringAsync(url);
            var raw = JsonConvert.DeserializeObject<BookingHotelReviewsResponse>(json);
            return HotelMapper.ToReviewDtos(raw ?? new BookingHotelReviewsResponse());
        }
        public Task<HotelDetailDto> GetHotelDetailAsync(int hotelId)
        {
            throw new NotImplementedException();
        }
        public async Task<List<string>> GetHotelPhotosAsync(int hotelId)
        {
            var url = $"https://{Host}/api/v1/hotels/getHotelPhotos?hotel_id={hotelId}";
            var json = await _httpClient.GetStringAsync(url);
            var raw = JsonConvert.DeserializeObject<BookingHotelPhotosResponse>(json);
            return raw?.Data?.Select(p => p.Url).ToList() ?? new List<string>();
        }
        public async Task<string> GetHotelDescriptionAsync(int hotelId)
        {
            var url = $"https://{Host}/api/v1/hotels/getDescriptionAndInfo?hotel_id={hotelId}&languagecode=en-us";
            var json = await _httpClient.GetStringAsync(url);
            var raw = JsonConvert.DeserializeObject<BookingHotelDescriptionResponse>(json);
            return HotelMapper.ExtractAboutText(raw ?? new BookingHotelDescriptionResponse());
        }
    }
}
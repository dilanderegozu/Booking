using HotelCore.BusinessLayer.Abstract;
using HotelCore.DtoLayer.BookingDtos;
using HotelCore.DtoLayer.External;
using HotelCoreRapid.BusinessLayer.Concrete;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelCore.BusinessLayer.Concrete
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
            Console.WriteLine(json); // GEÇİCİ — gerçek cevabı görmek için
            dynamic parsed = JsonConvert.DeserializeObject(json)!;
            return parsed?.data?[0]?.dest_id?.ToString();
        }

        public Task<HotelDetailDto> GetHotelDetailAsync(int hotelId)
        {
            throw new NotImplementedException();
        }

        public Task<List<HotelReviewDto>> GetHotelReviewsAsync(int hotelId)
        {
            throw new NotImplementedException();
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
                return new HotelListResultDto(); // API boş/hatalı cevap verirse, boş liste dön, patlama

            return HotelMapper.ToResultDto(raw);
        }

        // GetHotelDetailAsync, GetHotelReviewsAsync — HotelDetailDto/HotelReviewDto
        // dolduğunda birlikte yazacağız, şimdilik interface'te olsalar bile
        // buraya henüz eklemedim, sırası gelince ekleriz.
    }
}
  
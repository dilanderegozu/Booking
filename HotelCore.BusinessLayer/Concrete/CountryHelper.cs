
using System.Globalization;

namespace HotelCoreRapid.BusinessLayer.Concrete
{
    public static class CountryHelper
    {
        public static string GetCountryName(string? countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return string.Empty;

            try
            {
                var region = new RegionInfo(countryCode.ToUpperInvariant());
                return region.DisplayName;
            }
            catch
            {
                return countryCode;
            }
        }
    }
}
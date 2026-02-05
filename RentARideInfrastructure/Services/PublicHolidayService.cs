using RentARideApplication.Common.Interfaces;
using System.Text.Json;
using System.Net.Http;

namespace RentARideInfrastructure.Services
{
    public class PublicHolidayService : IPublicHolidayService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PublicHolidayService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> IsHolidayAsync(DateTime date, string countryCode)
        {
            var client = _httpClientFactory.CreateClient();
            var year = date.Year;
            var url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/{countryCode}";

            try
            {
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);
                    foreach (var element in doc.RootElement.EnumerateArray())
                    {
                        if (element.TryGetProperty("date", out var dateProp) && 
                            DateTime.TryParse(dateProp.GetString(), out var holidayDate))
                        {
                           if (holidayDate.Date == date.Date) return true;
                        }
                    }
                }
            }
            catch
            {
                // In production, log error
            }
            return false;
        }
    }
}

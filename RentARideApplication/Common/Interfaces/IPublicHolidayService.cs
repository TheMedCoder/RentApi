namespace RentARideApplication.Common.Interfaces
{
    public interface IPublicHolidayService
    {
        Task<bool> IsHolidayAsync(DateTime date, string countryCode);
    }
}

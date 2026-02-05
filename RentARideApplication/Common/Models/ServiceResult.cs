namespace RentARideApplication.Common.Models
{
    public class ServiceResult<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string? ErrorMessage { get; set; }
        public int StatusCode { get; set; } = 200;

        public static ServiceResult<T> Success(T data) => new() { IsSuccess = true, Data = data, StatusCode = 200 };
        public static ServiceResult<T> Failure(string errorMessage, int statusCode = 400) => new() { IsSuccess = false, ErrorMessage = errorMessage, StatusCode = statusCode };
    }
}

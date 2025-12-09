namespace Logistics.Shared.Dtos
{
    public class ResultDto<T>
    {
        public bool IsSuccess { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;

        public ResultDto() { }

        public static ResultDto<T> Success(T data, string message = "")
        {
            return new ResultDto<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message
            };
        }

        public static ResultDto<T> Failure(string message)
        {
            return new ResultDto<T>
            {
                IsSuccess = false,
                Data = default,
                Message = message
            };
        }
    }
}

namespace Fartak.API.Framework
{
    public class ApiResponse
    {
     
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public IEnumerable<string>? Errors { get; set; }

            public static ApiResponse Succeeded(string message = "")
            {
                return new ApiResponse
                {
                    Success = true,
                    Message = message
                };
            }

            public static ApiResponse Failed(string message, IEnumerable<string>? errors = null)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = message,
                    Errors = errors
                };
            }
        }

        public class ApiResponse<T> : ApiResponse
        {
            public T? Data { get; set; }

            public static ApiResponse<T> Succeeded(T data, string message = "")
            {
                return new ApiResponse<T>
                {
                    Success = true,
                    Message = message,
                    Data = data
                };
            }

            public new static ApiResponse<T> Failed(string message, IEnumerable<string>? errors = null)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = message,
                    Errors = errors
                };
            }
        }
    
}

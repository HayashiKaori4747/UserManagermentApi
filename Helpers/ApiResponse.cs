namespace UserManagementApi.Helpers{
     public class ApiResponse{
        public int StatusCode {get; set;}
        public string Message {get; set;} = string.Empty;
        public object? Content {get; set;}
        public DateTime DateTime {get; set;} = DateTime.Now;

        public static ApiResponse Success (object? data, string message = "Thành công")
        {
            return new ApiResponse{
                StatusCode = 200,
                Message = message,
                Content = data,
                DateTime = DateTime.Now
            };
        }

        public static ApiResponse Error (int statusCode, string message)
        {
            return new ApiResponse {
                StatusCode = statusCode,
                Message = message,
                Content = null,
                DateTime = DateTime.Now
            };
        }
    }
}
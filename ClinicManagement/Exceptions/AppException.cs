namespace ClinicManagement.Exceptions
{
    public class AppException:Exception
    {
        public int StatusCode { get; set; }

        public AppException(String message, int statusCode):base(message)
        {
            StatusCode = statusCode;
        }
    }
}

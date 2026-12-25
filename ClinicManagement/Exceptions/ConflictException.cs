namespace ClinicManagement.Exceptions
{
    public class ConflictException:AppException
    {
        public ConflictException(String message):base(message,StatusCodes.Status409Conflict)
        {
            
        }
    }
}

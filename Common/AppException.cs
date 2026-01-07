namespace KomunaliniuP.Common
{
    public class AppException : Exception
    {
        public ErrorCode Code { get; }

        public AppException(ErrorCode code, string? debugMessage = null, Exception? inner = null)
             : base(debugMessage, inner)
        

        {
            Code = code;
        }
    }
}

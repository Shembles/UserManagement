namespace UserManagement.Core.Enums
{
    public enum EResponseCode
    {
        Success = 1,
        Failed = 2
    }
    public class EResponseMessage
    {
        public const string Success = "Success";
        public const string Failed = "Failed";
        public const string InternalServerError = "Internal Server Error";
    }
}

namespace CafeSelfService.DTO
{
    public enum AuthErrorCode
    {
        None,
        InvalidLoginOrPasswordFormat,
        InvalidRegistrationData,
        LoginTaken,
        StorageUnavailable,
        InvalidCredentials,
        TestAccountNotFound
    }

    public class AuthResultDto
    {
        public string Login { get; set; }
        public short? Role { get; set; }
        public bool HasManagementAccess { get; set; }
        public AuthErrorCode Error { get; set; }
    }
}

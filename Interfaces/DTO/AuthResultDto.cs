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
        public short? Role { get; set; }
        public AuthErrorCode Error { get; set; }
    }
}

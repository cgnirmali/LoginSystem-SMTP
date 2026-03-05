namespace LoginSystem.Interfaces;

public interface IOtpService
{
    Task SendOtpToEmailAsync(string email);
    Task<bool> VerifyOtpAsync(string email, string otp);

}

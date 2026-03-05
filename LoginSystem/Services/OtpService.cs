using LoginSystem.Interfaces;
using LoginSystem.Models;

namespace LoginSystem.Services;

public class OtpService(IEmailService emailService, IOtpRepository otpRepository) : IOtpService
{
    private const int OtpLength = 4;
    private const int ExpiryMinutes = 10;

    public async Task SendOtpToEmailAsync(string email)
    {
        var otpCode = GenerateOtp();
        var createdAt = DateTime.UtcNow;
        var expiresAt = createdAt.AddMinutes(ExpiryMinutes);

        var userOtp = new UserOtp
        {
            Id = Guid.NewGuid(),
            Email = email,
            OtpCode = otpCode,
            CreatedAt = createdAt,
            ExpiresAt = expiresAt,
            IsUsed = false
        };

        await otpRepository.AddAsync(userOtp);

        var subject = "Your OTP Code";
        var body = $@"
            <p>Your one-time password is: <strong>{otpCode}</strong></p>
            <p>It is valid for {ExpiryMinutes} minutes. Do not share this code.</p>
        ".Trim();

        await emailService.SendEmailAsync(email, subject, body);
    }

    public async Task<bool> VerifyOtpAsync(string email, string otp)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(otp))
            throw new ArgumentException("OTP is required.");

        var existingOtp = await otpRepository.GetLatestActiveOtp(email);

        if (existingOtp == null)
            throw new Exception("No OTP found for this email.");

        if (existingOtp.IsUsed)
            throw new Exception("OTP has already been used.");

        if (existingOtp.ExpiresAt <= DateTime.UtcNow)
            throw new Exception("OTP has expired.");

        if (!string.Equals(existingOtp.OtpCode, otp, StringComparison.Ordinal))
            throw new Exception("Invalid OTP.");

        existingOtp.IsUsed = true;

        await otpRepository.UpdateAsync(existingOtp);

        return true;
    }

    private static string GenerateOtp()
    {
        var random = new Random();
        return random.Next(1234, 7894).ToString();
    }
}

using LoginSystem.Models;

namespace LoginSystem.Interfaces;

public interface IOtpRepository
{
    Task<UserOtp> AddAsync(UserOtp user);

    Task<UserOtp?> GetLatestActiveOtp(string email);

    Task UpdateAsync(UserOtp user);
}

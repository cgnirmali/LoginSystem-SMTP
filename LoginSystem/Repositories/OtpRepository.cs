using LoginSystem.Interfaces;
using LoginSystem.Models;

using Microsoft.EntityFrameworkCore;

namespace LoginSystem.Repositories;

public class OtpRepository(AppDbContext _dbContext) : IOtpRepository
{
    public async Task<UserOtp> AddAsync(UserOtp user)
    {
        var savedEntity = await _dbContext.UserOtps.AddAsync(user);
        await _dbContext.SaveChangesAsync();
        return savedEntity.Entity;
    }

    public async Task UpdateAsync(UserOtp user)
    {
        _dbContext.UserOtps.Update(user);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<UserOtp?> GetLatestActiveOtp(string email)
    {
        return await _dbContext.UserOtps
        .Where(x => x.Email == email && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow)
        .OrderByDescending(x => x.CreatedAt)
        .FirstOrDefaultAsync();
    }
    public async Task DeleteAsync(UserOtp user)
    {
        _dbContext.UserOtps.Remove(user);
        await _dbContext.SaveChangesAsync();
    }
}

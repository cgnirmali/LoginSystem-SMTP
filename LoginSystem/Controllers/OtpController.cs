using LoginSystem.Interfaces;
using LoginSystem.Models;

using Microsoft.AspNetCore.Mvc;

namespace LoginSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OtpController(IOtpService otpService) : ControllerBase
{
    [HttpPost("send")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest("Email is required.");

        try
        {
            await otpService.SendOtpToEmailAsync(request.Email.Trim());
            return Ok("OTP sent successfully to your email.");
        }
        catch (Exception)
        {
            return StatusCode(500, "Failed to send OTP. Please try again.");
        }
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyOtp(string email, string otpCode)
    {
        var isValid = await otpService.VerifyOtpAsync(email.Trim(), otpCode.Trim());
        if (!isValid)
            return BadRequest("Invalid or expired OTP. Please request a new one.");

        return Ok("OTP verified successfully.");
    }
}

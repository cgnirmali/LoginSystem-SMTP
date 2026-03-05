using LoginSystem.Interfaces;
using LoginSystem.Models;

using Microsoft.AspNetCore.Mvc;

namespace LoginSystem.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmailController(IEmailService _emailService) : ControllerBase
{


    [HttpPost]
    public async Task<IActionResult> SendEmail(SendEmailRequest request)
    {
        try
        {
            await _emailService.SendEmailAsync(request.To, request.Subject, request.Body);
            return Ok("Email sent successfully!");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Could not send email.");
        }
    }
}

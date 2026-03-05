using System.ComponentModel.DataAnnotations;

namespace LoginSystem.Models;

public class SendOtpRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using  Fermy_BackEnd.DTOs;
using SendGrid;
using SendGrid.Helpers.Mail;

[Route("api/[controller]")]
[ApiController]
public class ContactController : ControllerBase
{
    private readonly EmailSettings _emailSettings;

    public ContactController(IOptions<EmailSettings> emailSettings)
    {
        _emailSettings = emailSettings.Value;
    }

    [HttpPost("contact-us")]
    [AllowAnonymous]
    public async Task<IActionResult> ContactUs([FromBody] ContactUsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var apiKey = _emailSettings.ApiKey;
        var client = new SendGridClient(apiKey);

        var from = new EmailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
        var to = new EmailAddress("care@firmy.tech", "Firmy Support");

        string emailBody = $@"
        <h3>New Contact Request</h3>
        <p><strong>Name:</strong> {dto.FirstName} {dto.LastName}</p>
        <p><strong>Email:</strong> {dto.Email}</p>
        <p><strong>Phone:</strong> {dto.PhoneNumber}</p>
        <p><strong>Subject:</strong> {dto.Subject}</p>
        <p><strong>Description:</strong><br />{dto.Description}</p>
        ";

        var msg = MailHelper.CreateSingleEmail(from, to, dto.Subject, dto.Description, emailBody);

        var response = await client.SendEmailAsync(msg);

        if (response.IsSuccessStatusCode)
            return Ok(new { message = "Your message has been received. We will contact you soon." });

        return StatusCode(500, "Failed to send email. Please try again later.");
    }
}

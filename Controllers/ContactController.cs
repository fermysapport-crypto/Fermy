using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Localization;
using Fermy_BackEnd.DTOs;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly EmailSettings _emailSettings;
        private readonly IStringLocalizer<ContactController> _localizer;

        public ContactController(IOptions<EmailSettings> emailSettings, IStringLocalizer<ContactController> localizer)
        {
            _emailSettings = emailSettings.Value;
            _localizer = localizer;
        }

        [HttpPost("contact-us")]
        [AllowAnonymous]
        public async Task<IActionResult> ContactUs([FromBody] ContactUsDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    signal = false,
                    data = (object?)null,
                    message = _localizer["InvalidData"]
                });
            }

            var apiKey = _emailSettings.ApiKey;
            var client = new SendGridClient(apiKey);

            var from = new EmailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName);
            var to = new EmailAddress("care@firmy.tech", "Firmy Support");

            string emailBody = $@"
                <h3>{_localizer["NewContactRequest"]}</h3>
                <p><strong>{_localizer["Name"]}:</strong> {dto.FirstName} {dto.LastName}</p>
                <p><strong>{_localizer["Email"]}:</strong> {dto.Email}</p>
                <p><strong>{_localizer["Phone"]}:</strong> {dto.PhoneNumber}</p>
                <p><strong>{_localizer["Subject"]}:</strong> {dto.Subject}</p>
                <p><strong>{_localizer["Description"]}:</strong><br />{dto.Description}</p>
            ";

            var msg = MailHelper.CreateSingleEmail(from, to, dto.Subject, dto.Description, emailBody);

            var response = await client.SendEmailAsync(msg);

            if (response.IsSuccessStatusCode)
            {
                return Ok(new
                {
                    signal = true,
                    data = (object?)null,
                    message = _localizer["ContactSuccess"]
                });
            }

            return StatusCode(500, new
            {
                signal = false,
                data = (object?)null,
                message = _localizer["ContactFailed"]
            });
        }
    }
}

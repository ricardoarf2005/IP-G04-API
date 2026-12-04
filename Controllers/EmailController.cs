using AssetLog.Api.DTOs;
using AssetLog.Api.Services.EmailService;
using Microsoft.AspNetCore.Mvc;

namespace AssetLog.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> SendEmail(
            [FromBody] SendEmailDto request,
            CancellationToken cancellationToken)
        {
            try
            {
                var sent = await _emailService.SendEmailAsync(
                    request.ToEmail,
                    request.Subject,
                    request.Body,
                    cancellationToken);

                if (!sent)
                {
                    return StatusCode(
                        StatusCodes.Status502BadGateway,
                        new { message = "Email could not be sent." });
                }

                return Ok(new { message = "Email sent successfully." });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { message = exception.Message });
            }
        }
    }
}
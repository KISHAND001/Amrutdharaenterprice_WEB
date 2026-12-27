using Amrutdhara.API.Models;
using Amrutdhara.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace Amrutdhara.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public sealed class ContactController(IContactService contactService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] ContactRequest request, CancellationToken cancellationToken)
    {
        var sent = await contactService.SubmitAsync(request, cancellationToken);
        if (!sent)
        {
            return StatusCode(502, new
            {
                message = "Email send failed."
            });
        }

        return Ok(new { message = "Thank you. Your enquiry has been received." });
    }
   
}

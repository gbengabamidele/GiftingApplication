using Entities;
using Microsoft.AspNetCore.Mvc;
using Service.Contract;
using Service.DTO;

namespace Giftingplatfrom.Controllers
{
[Route("api/[controller]")]
    [ApiController]
    public class RecipientController : ControllerBase
    {
        IRecipientService _recipientService;
        public RecipientController(IRecipientService recipientService)
        {
            _recipientService = recipientService        ;
        }

        [HttpPost("create-recipient")]
        public IActionResult CreateRecipient(RecipientDTO recipient)
        {
           var result = _recipientService.AddRecipient(recipient);
            return Ok(result);
        }
   
    }
}

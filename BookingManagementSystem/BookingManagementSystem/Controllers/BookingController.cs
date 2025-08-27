using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("bookings")]
    public class BookingController : Controller
    {
        [HttpPost]
        public async Task<IActionResult> AddBooking()
        {
            return Ok();
        }
    }
}

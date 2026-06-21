using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Rooms
{
    [ApiController]
    [Route("[controller]")]
    public class RoomController : ControllerBase
    {
        [HttpGet(Name = "Check Haha")]
        public string Get()
        {
            return "Haha";
        }
    }
}

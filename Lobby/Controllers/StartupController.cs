using Lobby.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lobby.Controllers
{    
    [ApiController]
    [Route("/generateSession")]
    public class StartupController : ControllerBase
    {
        // GET
        [HttpGet]
        public SessionInfoModel Get()
        {    
            
            HttpContext.Session.SetString("id",HttpContext.Session.Id);

            return new SessionInfoModel()
            {
                Id = HttpContext.Session.Id
            };
        }
    }
}
using System;
using Lobby.Models;
using Lobby.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lobby.Controllers
{
    [ApiController]
    [Route("/login")]
    public class LoginController : ControllerBase
    {
        // POST
        [HttpPost]
        public SessionInfoModel Post([FromBody]LoginModel model)
        {
            HttpContext.Session.SetString("username",model.Username);
            
            var result = new SessionInfoModel()
            {
                Id = HttpContext.Session.Id,
                SessionExists = true,
                Success = true,
            };
            
            if (!RepositoryManager.PlayerRepository.SavePlayerSession(HttpContext.Session.Id, model.Username))
            {
                result.Success = false;
            }

            return result;
        }
        
        // GET
        [HttpGet]
        public SessionInfoModel Get()
        {
            var result = new SessionInfoModel();
            var username = HttpContext.Session.GetString("username");
            
            if (!(username is null))
            {
                result.SessionExists = true;
                result.Id = HttpContext.Session.Id;
                result.Success = true;
            }

            return result;
        }
    }
}
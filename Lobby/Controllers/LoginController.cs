using System;
using System.Collections.Generic;
using Lobby.Models;
using Lobby.Repositories;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;

namespace Lobby.Controllers
{    
    [EnableCors("mypolicy")]
    [ApiController]
    [Route("/login")]
    public class LoginController : ControllerBase
    {
        // POST
        [HttpPost]
        public SessionInfoModel Post([FromBody]LoginModel model)
        {
            HttpContext.Session.SetString("username", model.Username);
            Console.WriteLine(123);
            
            var result = new SessionInfoModel()
            {
                Id = model.Username+model.Username,//HttpContext.Session.Id,
                SessionExists = true,
                Success = true,
            };
            
            if (!RepositoryManager.PlayerRepository.SavePlayerSession(result.Id, model.Username))
            {
                result.Success = false;
            }
            
            var hasValues = Request.Headers.TryGetValue("Origin", out var value);
            if (hasValues)
            {
                Console.WriteLine(value);
            }
            
            Console.WriteLine(result.Id);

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
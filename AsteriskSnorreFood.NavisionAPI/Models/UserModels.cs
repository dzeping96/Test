using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace AsteriskSnorreFood.NavisionAPI.Models
{
    // Models used as parameters to AccountController actions.

    public class NavisionUser
    { 
        public string Username { get; set; }
        public string Password { get; set; }
    }

   
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealtcareApi.Dtos.User
{
    public class RefreshTokenDto
    {
         public string Username { get; set; }  
        public string RefreshToken { get; set; }=string.Empty;
    }
}
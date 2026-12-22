using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

namespace BusinessObject.DTOs

{

    public class LoginRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class RegisterRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Name { get; set; }
    }
    



    public class CreateHashPasswordDTO
    {
        public required byte[] Salt { get; set; }
        public required byte[] HashedPassword { get; set; }
    }
    
}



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

namespace BusinessObject.DTOs.Auth
{
    
}

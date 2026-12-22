

using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs
{
    public class LoginRequest
    {
        [Required, EmailAddress, MaxLength(45)]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }

    public class RegisterRequest
    {
        [Required, EmailAddress, MaxLength(45)]
        public required string Email { get; set; }

        [Required, MinLength(8), MaxLength(72)]
        public required string Password { get; set; }

        [Required, MaxLength(100)]
        public required string Name { get; set; }
    }

    public class CreateHashPasswordDTO
    {
        public required byte[] Salt { get; set; }
        public required byte[] HashedPassword { get; set; }
    }
}

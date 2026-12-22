

using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs
{
    public class LoginRequest
    {
        [Required, EmailAddress, MaxLength(45)]
        public required string Email { get; set; } = null!;

        [Required]
        public required string Password { get; set; } = null!;
    }

    public class RegisterRequest
    {
        [Required, EmailAddress, MaxLength(45)]
        public required string Email { get; set; } = null!;

        [Required, MinLength(8), MaxLength(72)]
        public required string Password { get; set; } = null!;

        [Required, MaxLength(100)]
        public required string Name { get; set; } = null!;
    }

    public class CreateHashPasswordDTO
    {
        public required byte[] Salt { get; set; } = null!;
        public required byte[] HashedPassword { get; set; } = null!;
    }

    public class RefreshTokenRequest
    {
        [Required]
        public required string RefreshToken { get; set; } = null!;
    }
}

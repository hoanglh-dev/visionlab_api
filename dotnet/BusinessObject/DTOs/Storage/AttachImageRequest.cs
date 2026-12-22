using System.ComponentModel.DataAnnotations;

namespace BusinessObject.DTOs.Storage
{
    public class AttachImageRequest
    {
        [Required]
        public string Url { get; set; } = null!;
    }
}

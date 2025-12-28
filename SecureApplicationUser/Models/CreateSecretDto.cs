using System.ComponentModel.DataAnnotations;

namespace SecureApplicationUser.Models
{
    public class CreateSecretDto
    {
        [Required, StringLength(80)]
        public string Title { get; set; } = "";

        [Required, StringLength(2000)]
        public string Content { get; set; } = "";
    }
}

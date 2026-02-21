using System.ComponentModel.DataAnnotations;

namespace RegisterAndLoginApp.Models
{
    public class RegisterViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public List<string> Groups { get; set; } = new List<string>();
    }
}

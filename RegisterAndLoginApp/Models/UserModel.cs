using System.ComponentModel.DataAnnotations;

namespace RegisterAndLoginApp.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Salt { get; set; } = string.Empty;

        public string Groups { get; set; } = string.Empty;
    }
}

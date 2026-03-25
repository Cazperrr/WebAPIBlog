using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPIBlog.Data.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [StringLength(50)]
        public string UserName { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [JsonIgnore]
        public ICollection<BlogPost>? Posts { get; set; }

        [JsonIgnore]
        public ICollection<BlogComment>? Comments { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPIBlog.Data.Entities
{
    public class BlogPost
    {
        [Key]
        public int BlogPostId { get; set; }

        [Required, StringLength(25)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Content { get; set; }

        public int CategoryId { get; set; }

        public BlogCategory? Category { get; set; }

        [Required]
        public int UserId { get; set; }

        public User? User { get; set; }

        [JsonIgnore]
        public ICollection<BlogComment>? Comments { get; set; }
    }
}

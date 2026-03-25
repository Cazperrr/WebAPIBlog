using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPIBlog.Data.Entities
{
    public class BlogCategory
    {
        [Key]
        public int BlogCategoryId { get; set; }

        [Required, StringLength(25)]
        public string Name { get; set; }

        [JsonIgnore]
        public ICollection<BlogPost>? Posts { get; set; }
    }
}

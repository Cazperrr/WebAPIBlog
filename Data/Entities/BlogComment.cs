using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace WebAPIBlog.Data.Entities
{
    public class BlogComment
    {
        [Key]
        public int BlogCommentId { get; set; }

        [StringLength(100)]
        public string Text { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public int BlogPostId { get; set; }

        public BlogPost? BlogPost { get; set; }
    }
}

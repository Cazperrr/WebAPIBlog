using Microsoft.EntityFrameworkCore;
using WebAPIBlog.Data.Entities;

namespace WebAPIBlog.Data
{
    public class BlogDb : DbContext
    {
        public BlogDb(DbContextOptions options) : base(options)
        {
        }

        public DbSet<BlogCategory> blogCategories { get; set; }
        public DbSet<BlogComment> blogComments { get; set; }
        public DbSet<BlogPost> blogPosts { get; set; }
        public DbSet<User> users { get; set; }


        //User => BlogPost => Comment
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BlogComment>()
                .HasOne(bc => bc.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(bc => bc.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BlogPost>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BlogComment>()
                .HasOne(bc => bc.BlogPost)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.BlogPostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
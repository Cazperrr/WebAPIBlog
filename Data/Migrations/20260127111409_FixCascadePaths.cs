using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAPIBlog.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_blogComments_blogPosts_BlogPostId",
                table: "blogComments");

            migrationBuilder.AddForeignKey(
                name: "FK_blogComments_blogPosts_BlogPostId",
                table: "blogComments",
                column: "BlogPostId",
                principalTable: "blogPosts",
                principalColumn: "BlogPostId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_blogComments_blogPosts_BlogPostId",
                table: "blogComments");

            migrationBuilder.AddForeignKey(
                name: "FK_blogComments_blogPosts_BlogPostId",
                table: "blogComments",
                column: "BlogPostId",
                principalTable: "blogPosts",
                principalColumn: "BlogPostId");
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Entities;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostController : ControllerBase
    {
        private readonly IBlogPostRepo _repo;
        private readonly IBlogPostService _service;

        public BlogPostController(IBlogPostRepo repo, IBlogPostService service)
        {
            _repo = repo;
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var posts = _repo.GetAll();

            if (posts == null)
                return NotFound();

            return Ok(posts);
        }

        [HttpGet("id")]
        public IActionResult GetById(int id)
        {
            var post = _repo.GetById(id);

            if (post == null)
                return NotFound();

            return Ok(post);
        }

        [HttpGet("search")]
        public IActionResult SearchByTitle(int? categoryId, string? title)
        {
            var posts = _repo.Search(categoryId, title);

            if (posts == null)
                return NotFound();

            return Ok(posts);
        }

        [HttpPost]
        public IActionResult Create(BlogPost post, int userId)
        {
            var success = _service.Create(post, userId);

            if (!success)
                return Unauthorized("Du måste vara inloggad");

            return Ok(post);
        }

        [HttpPut("update/{id}")]
        public IActionResult Update(int id, BlogPost updatedPost, int userId)
        {
            var existingPost = _repo.GetById(id);
            if (existingPost == null)
                return NotFound();

            var success = _service.Update(existingPost, userId);

            if (!success)
                return Unauthorized("Du får endast uppdatera dina inlägg");

            existingPost.Title = updatedPost.Title;
            existingPost.Content = updatedPost.Content;
            existingPost.CategoryId = updatedPost.CategoryId;

            _repo.Update(existingPost);

            return NoContent();
        }

        [HttpDelete("remove/{id}")]
        public IActionResult Delete(int id, int userId)
        {
            var post = _repo.GetById(id);
            if (post == null)
                return NotFound();

            var success = _service.Delete(post, userId);

            if (!success)
                return Unauthorized("Du får endast ta bort dina egna inlägg");

            return NoContent();
        }
    }
}

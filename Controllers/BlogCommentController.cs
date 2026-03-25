using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIBlog.Core.Enum;
using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data.Interfaces;

namespace WebAPIBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogCommentController : ControllerBase
    {
        IBlogCommentService _service;
        IBlogCommentRepo _repo;

        public BlogCommentController(IBlogCommentService service, IBlogCommentRepo repo)
        {
            _service = service;
            _repo = repo;
        }

        [HttpPost]
        public IActionResult Create(string text, int postId, int userId)
        {
            var result = _service.Create(text, postId, userId);

            return result switch
            {
                CommentCreateResult.NotLoggedIn =>
                    Unauthorized("Du måste vara inloggad"),

                CommentCreateResult.CannotCommentOwnPost =>
                    BadRequest("Du kan inte kommentera ditt eget inlägg"),

                CommentCreateResult.PostNotFound =>
                    NotFound("Inlägget finns inte"),

                CommentCreateResult.Success =>
                    Ok(),

                _ => StatusCode(500)
            };
        }

        [HttpGet("post/{postId}")]
        public IActionResult GetByPost(int postId)
        {
            var post = _repo.GetByPostId(postId);
            if (post == null)
                return NotFound();

            return Ok(post);
        }

        [HttpDelete("remove/{id}")]
        public IActionResult Delete(int id, int userId)
        {
            var success = _service.Delete(id, userId);

            if (!success)
                return Unauthorized("Du får bara ta bort dina egna kommentarer");

            return Ok();
        }
    }
}

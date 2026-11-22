using CarShop.Dtos.Post;
using CarShop.Exceptions;
using CarShop.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarShop.Controllers
{
    [Route("api/posts")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly PostService _postService;
        public PostController(PostService postService)
        {
            _postService = postService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreatePostRequest createPostRequest)
        {
            Claim claim= User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            int? postId = await _postService.CreatePostAsync(userId, createPostRequest);
            if(postId == null)
            {
                return Problem(statusCode: 400, title: "內容不可以為空");
            }
            return Ok(postId);
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts([FromQuery] PostQuery postQuery)
        {
            var result = await _postService.GetPostsAsync(postQuery);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostDetail([FromRoute]int id)
        {
            var result = await _postService.GetPostDetailAsync(id);
            if(result == null)
            {
                return Problem(statusCode: 404, title: "找不到該篇文章");
            }
            return Ok(result);
        }

        [HttpPost("{id}/comments")]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentRequest createCommentRequest, [FromRoute] int id)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            try
            {
                int commentId = await _postService.CreateCommentAsync(id, userId, createCommentRequest);
                return Ok(commentId);
            }
            catch(NotFoundException ex)
            {
                return Problem(statusCode: 404, title:ex.Message);
            }
            catch (BadRequestException ex)
            {
                return Problem(statusCode: 400, title: ex.Message);
            }
        }
    }
}

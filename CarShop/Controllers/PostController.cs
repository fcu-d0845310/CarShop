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
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            int postId = await _postService.CreatePostAsync(userId, createPostRequest);
            return Ok(postId);
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts([FromQuery] PostQuery postQuery)
        {
            var result = await _postService.GetPostsAsync(postQuery);
            return Ok(result);
        }

        [HttpGet("/api/me/posts")]   // 開頭是/，不接在 api/posts 後面
        [Authorize]
        public async Task<IActionResult> GetMyPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            var result = await _postService.GetMyPostsAsync(userId, page, pageSize);
            return Ok(result);
        }

        
        [HttpGet("brands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _postService.GetBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("{postId}")]
        public async Task<IActionResult> GetPostDetail([FromRoute] int postId)
        {
            var result = await _postService.GetPostDetailAsync(postId);
            return Ok(result);
        }

        [HttpPost("{postId}/comments")]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentRequest createCommentRequest, [FromRoute] int postId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);


            int commentId = await _postService.CreateCommentAsync(postId, userId, createCommentRequest);
            return Ok(commentId);
        }

        [HttpPut("{postId}")]
        [Authorize]
        public async Task<IActionResult> UpdatePost([FromBody] CreatePostRequest createPostRequest, [FromRoute] int postId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _postService.UpdatePostAsync(postId, userId, createPostRequest);
            return NoContent();    
        }

        [HttpPut("{postId}/comments/{commentId}")]
        [Authorize]
        public async Task<IActionResult> UpdateComment([FromBody] UpdateCommentRequest updateCommentRequest, [FromRoute] int postId, [FromRoute] int commentId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _postService.UpdateCommentAsync(postId, commentId ,userId, updateCommentRequest);
            return NoContent();
        }

        [HttpDelete("{postId}")]
        [Authorize]
        public async Task<IActionResult> DeletePost(int postId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _postService.DeletePostAsync(postId,userId);
            return NoContent();
        }

        [HttpDelete("{postId}/comments/{commentId}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int postId, int commentId)
        {
            Claim claim = User.FindFirst("sub")!;
            int userId = int.Parse(claim.Value);

            await _postService.DeleteCommentAsync(postId, commentId, userId);
            return NoContent();
        }

        [HttpPost("images")]
        [Authorize]
        public async Task<IActionResult> UploadFile(IFormFile? upload, CancellationToken ct) // 參數名稱必須叫 upload：CKEditor 上傳時的表單欄位名稱固定是 "upload"
        {
            try
            {
                var url = await _postService.UploadImageAsync(upload, ct);
                return Ok(new { url });
            }
            catch (BadRequestException ex)
            {
                return BadRequest(new { error = new { message = ex.Message } });
            }
        }
    }
}

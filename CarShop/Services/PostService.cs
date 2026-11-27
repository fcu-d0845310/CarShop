using AngleSharp.Html.Parser;
using CarShop.Data;
using CarShop.Data.Entities;
using CarShop.Dtos.Common;
using CarShop.Dtos.Post;
using CarShop.Exceptions;
using CarShop.Infrastructure.Storage;
using Ganss.Xss;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services
{
    public class PostService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IFileStorage _fileStorage;
        public PostService(AppDbContext appDbContext, IFileStorage fileStorage)
        {
            _appDbContext = appDbContext;
            _fileStorage = fileStorage;
        }
        public async Task<int> CreatePostAsync(int userId, CreatePostRequest createPostRequest)
        {
            if(createPostRequest.CarId != null)
            {
                if(!await _appDbContext.Cars.AnyAsync(c => c.Id == createPostRequest.CarId))
                {
                    createPostRequest.CarId = null;
                }
            }
            string? checkResult = Sanitize(createPostRequest.Content);//處理ckeditor的結果

            if(checkResult == null)
            {
                throw new BadRequestException("文章內容不可為空");
            }
            CarPost p = new CarPost
            {
                CarId = createPostRequest.CarId,
                UserId = userId,
                Title = createPostRequest.Title,
                Content = checkResult,
                Category = createPostRequest.Category,
            };

            _appDbContext.CarPosts.Add(p);
            await _appDbContext.SaveChangesAsync();

            return p.Id;
        }

        public async Task<PostDetail> GetPostDetailAsync(int postId)
        {
           var post =  await _appDbContext.CarPosts.AsNoTracking()
                .Where(p => p.Id == postId)
                .Select(p => new PostDetail
                {
                    Id = p.Id,
                    CarId = p.CarId,
                    AuthorId = p.UserId,
                    AuthorName = p.User.Name,   
                    Title = p.Title,
                    Content= p.Content,
                    Category = p.Category,
                    CreatedAt = DateTime.SpecifyKind(p.CreatedAt, DateTimeKind.Utc),
                    CarName = p.Car != null ? p.Car.Brand + " " + p.Car.Model : null
                })
                .FirstOrDefaultAsync();
            if(post == null)
            {
                throw new NotFoundException("找不到該篇文章");
            }

            var comments = await _appDbContext.CarPostComments.AsNoTracking()
                .Where (c => c.PostId == postId)
                .OrderBy(c => c.CreatedAt)
                .ThenBy(c => c.Id)
                .Select(c => new CommentItem
                {
                    Id = c.Id,
                    ParentId = c.ParentId,
                    Content = c.Content,
                    AuthorId=c.UserId,
                    AuthorName=c.User.Name,
                    CreatedAt = DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc),
                })
                .ToListAsync();

            var firstComment = comments.Where(c => c.ParentId == null).ToList();

            foreach(CommentItem c in firstComment)
            {
                c.Replies = comments.Where(x => x.ParentId == c.Id).ToList();
            }
            post.Comments = firstComment;

            return post;


        }

        public async Task<PageResult<PostListItem>> GetPostsAsync(PostQuery postQuery)
        {
            if(postQuery.Page < 1)
            {
                postQuery.Page = 1;
            }

            if(postQuery.PageSize < 1)
            {
                postQuery.PageSize = 20;
            }
            else if(postQuery.PageSize > 50)
            {
                postQuery.PageSize = 50;
            }

            //組合查詢條件
            var query = _appDbContext.CarPosts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(postQuery.Keyword))
            {
                string keyword = postQuery.Keyword.Trim();
                // 車名是品牌和車型接起來，輸入 Toyota、Altis、Toyota Altis 都找得到
                query = query.Where(p => p.Title.Contains(keyword)
                    || (p.Car != null && (p.Car.Brand + " " + p.Car.Model).Contains(keyword)));
            }

            if(postQuery.CarId != null)
            {
                query = query.Where(c => c.CarId == postQuery.CarId);
            }
            
           
            if(!string.IsNullOrEmpty(postQuery.Category))
            {
                query = query.Where(c => c.Category == postQuery.Category);
            }


            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
                .Skip((postQuery.Page - 1) * postQuery.PageSize)
                .Take(postQuery.PageSize)
                .Select(p => new PostListItem
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category,
                    CreatedAt = DateTime.SpecifyKind(p.CreatedAt, DateTimeKind.Utc),//時區不對會有問題所以在這裡轉換
                    AuthorName = p.User.Name,    
                    CarId = p.CarId,
                    CarName = p.Car != null ? p.Car.Brand + " " + p.Car.Model : null,
                    CommentCount = p.CarPostComments.Count()
                })
                .ToListAsync();

            return new PageResult<PostListItem>
            {
                Items = items,
                Page = postQuery.Page,
                PageSize = postQuery.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<int> CreateCommentAsync(int postId, int userId, CreateCommentRequest createCommentRequest)
        {
            if (!await _appDbContext.CarPosts.AnyAsync(p => p.Id == postId))
            {
                throw new NotFoundException("貼文不存在");
            }
            if(createCommentRequest.ParentId != null)
            {
                var parent = await _appDbContext.CarPostComments.AsNoTracking().Where(c => c.Id == createCommentRequest.ParentId).FirstOrDefaultAsync();
                if(parent == null || parent.PostId != postId)
                {
                    throw new BadRequestException("回覆的留言不存在");
                }
                if(parent.ParentId != null)
                {
                    createCommentRequest.ParentId = parent.ParentId;
                }
            }

            CarPostComment comment = new CarPostComment
            {
                PostId = postId,
                UserId = userId,
                Content = createCommentRequest.Content,
                ParentId = createCommentRequest.ParentId,
            };

            _appDbContext.CarPostComments.Add(comment);
            await _appDbContext.SaveChangesAsync();

            return comment.Id;
        }

        public async Task UpdatePostAsync(int postId, int userId, CreatePostRequest createPostRequest)//這裡編輯跟新增貼文共用Dto
        {
            var post = await _appDbContext.CarPosts.Where(p => p.Id == postId).FirstOrDefaultAsync();

            if (post == null)
            {
                throw new NotFoundException("找不到該篇貼文");
            }
            if(post.UserId != userId)
            {
                throw new ForbiddenException("您沒有編輯的權限");
            }

            if (createPostRequest.CarId != null)
            {
                if (!await _appDbContext.Cars.AnyAsync(c => c.Id == createPostRequest.CarId))
                {
                    createPostRequest.CarId = null;
                }
            }

            string? checkResult = Sanitize(createPostRequest.Content);//處理ckeditor的結果

            if (checkResult == null)
            {
                throw new BadRequestException("文章內容不可為空");
            }

            post.CarId = createPostRequest.CarId;
            post.Title = createPostRequest.Title;
            post.Content = checkResult;
            post.Category = createPostRequest.Category;

            await _appDbContext.SaveChangesAsync();

        }

        public async Task UpdateCommentAsync(int postId, int commentId, int userId, UpdateCommentRequest updateCommentRequest)
        {
            var comment = await _appDbContext.CarPostComments.Where(c => c.Id == commentId && c.PostId == postId).FirstOrDefaultAsync();

            if(comment == null)
            {
                throw new NotFoundException("該則留言不存在");
            }

            if(comment.UserId !=userId)
            {
                throw new ForbiddenException("您沒有編輯該留言的權限");
            }

            comment.Content = updateCommentRequest.Content;

            await _appDbContext.SaveChangesAsync();

        }

        public async Task DeletePostAsync(int postId, int userId)
        {
            var post = await _appDbContext.CarPosts.Where(p => p.Id == postId).FirstOrDefaultAsync();

            if(post == null)
            {
                throw new NotFoundException("找不到該篇文章");
            }

            if(post.UserId != userId)
            {
                throw new ForbiddenException("您沒有刪除該文章的權限");
            }

            var comments = await _appDbContext.CarPostComments.Where(c => c.PostId == postId).ToListAsync();

            _appDbContext.CarPostComments.RemoveRange(comments);
            _appDbContext.CarPosts.Remove(post);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteCommentAsync(int postId, int commentId, int userId)
        {
            var comment = await _appDbContext.CarPostComments.Where(c => c.Id == commentId && c.PostId == postId).FirstOrDefaultAsync();

            if(comment == null)
            {
                throw new NotFoundException("該則留言不存在");
            }

            if(comment.UserId != userId)
            {
                throw new ForbiddenException("您沒有刪除該留言的權限");
            }

            var replies = await _appDbContext.CarPostComments.Where(c => c.ParentId == commentId).ToListAsync();

            _appDbContext.CarPostComments.RemoveRange(replies);
            _appDbContext.CarPostComments.Remove(comment);
            await _appDbContext.SaveChangesAsync();
        }

        // 上傳文章圖片檢查通過後存檔 回傳圖片網址 檢查失敗回傳BadRequestException
        public async Task<string> UploadImageAsync(IFormFile? file, CancellationToken ct)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            // 少於 12 bytes 不可能是圖片
            if (file == null || file.Length < 12)
            {
                throw new BadRequestException("請選擇圖片");
            }

            if(file.Length > 5 * 1024 * 1024)
            {
                throw new BadRequestException("檔案最多 5MB");
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if(!allowedExtensions.Contains(extension))
            {
                throw new BadRequestException("不支援的檔案格式");
            }

            // 讀出檔案開頭的 12 bytes（Magic Number)確認內容真的是圖片
            byte[] header = new byte[12];
            await using (var stream = file.OpenReadStream())
            {
                await stream.ReadExactlyAsync(header, ct);
            }

            if (!IsValidImage(header, extension))
            {
                throw new BadRequestException("檔案內容不是有效的圖片");
            }

            // 上面的 stream 已經讀過開頭了，重新開一次，才能從頭完整存檔
            await using var saveStream = file.OpenReadStream();
            return await _fileStorage.SaveAsync(saveStream, extension, ct);
        }




//===================================private方法============================================================
        // 過濾 CKEditor 送來的 HTML；過濾後沒有文字也沒有圖片時回傳 null
        private string? Sanitize(string content)
        {
            var san = new HtmlSanitizer();
            san.FilterUrl += (sender, e) =>
            {
                if (e.Tag.TagName == "IMG" && !e.OriginalUrl.StartsWith("/uploads/"))
                {
                    e.SanitizedUrl = null;
                }

            };
            string returnContent = san.Sanitize(content);

            // 解析過濾後的 HTML，檢查是否還有內容
            var doc = new HtmlParser().ParseDocument(returnContent);
            bool hasText = !string.IsNullOrWhiteSpace(doc.Body?.TextContent);
            bool hasImage = doc.QuerySelector("img[src]") != null;

            if (!hasText && !hasImage)
            {
                return null;
            }

            return returnContent;
        }

        // 依照副檔名比對檔案開頭的位元組，副檔名和實際內容必須是同一種格式
        private static bool IsValidImage(byte[] header, string extension)
        {
            switch (extension)
            {
                // JPG：FF D8 FF
                case ".jpg":
                case ".jpeg":
                    return header.AsSpan(0, 3).SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF });

                // PNG：89 50 4E 47 0D 0A 1A 0A（中間 50 4E 47 就是 "PNG"）
                case ".png":
                    return header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

                // WEBP：第 0～3 bytes 是 "RIFF"，第 8～11 bytes 是 "WEBP"（中間 4～7 bytes 是檔案大小，每張不同）
                case ".webp":
                    return header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
                        && header.AsSpan(8, 4).SequenceEqual("WEBP"u8);

                default:
                    return false;
            }
        }
    }
}

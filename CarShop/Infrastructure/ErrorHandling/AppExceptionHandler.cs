using CarShop.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CarShop.Infrastructure.ErrorHandling
{
    public class AppExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public AppExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int? statusCode;

            switch(exception)
            {
                case NotFoundException:
                    statusCode = 404;
                    break;

                case BadRequestException:
                    statusCode = 400;
                    break;

                case ConflictException:
                    statusCode = 409;
                    break;

                case UnauthorizedException:
                    statusCode = 401;
                    break;

                case ForbiddenException:
                    statusCode = 403;
                    break;

                default:
                    statusCode = null;
                    break;
            }

            if(statusCode == null)
            {
                return false;
            }

            httpContext.Response.StatusCode = statusCode.Value;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = { Status = statusCode, Title = exception.Message }
            });
        }
    }
}

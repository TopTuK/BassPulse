using System.Security.Claims;

namespace BassPulse.WebApi.Middlewares
{
    // Finds user id and puts it to context
    public class UserIdMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (true == context.User.Identity?.IsAuthenticated)
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                context.Items["UserId"] = userId;
            }

            await next(context);
        }
    }
}

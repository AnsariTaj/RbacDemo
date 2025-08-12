using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace RbacDemo.Middleware
{
    // Optional: you may implement custom middleware for advanced checks (claims, resource-based, etc).
    public class RoleAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleAuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext ctx)
        {
            // Example: could inspect token and implement custom checks.
            await _next(ctx);
        }
    }
}

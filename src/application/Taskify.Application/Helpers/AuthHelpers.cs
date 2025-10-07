using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Taskify.Application.Helpers
{
    public class AuthHelpers
    {
        private readonly IHttpContextAccessor? _contextAccessor;
        public AuthHelpers(IHttpContextAccessor? contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public Guid? GetCurrentUserId()
        {
            string? id = _contextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(id, out Guid userId) ? userId : null;
        }
    }
}

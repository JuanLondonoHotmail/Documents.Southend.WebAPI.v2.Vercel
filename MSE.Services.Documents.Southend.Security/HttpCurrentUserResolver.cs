using Microsoft.AspNetCore.Http;

namespace MSE.Services.Documents.Southend.Security;

public sealed class HttpCurrentUserResolver : ICurrentUserResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUserResolver(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public LogUserPrincipal CurrentUser()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.Identity?.IsAuthenticated == true && user is LogUserPrincipal principal
            ? principal
            : new LogUserPrincipal("UnknownUser", 0, [], false, false, string.Empty, string.Empty, string.Empty, "DemoSystem");
    }
}

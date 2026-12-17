namespace AccessControlApi.Middlewares;

public class MustChangePasswordMiddleware
{
    private readonly RequestDelegate _next;

    public MustChangePasswordMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var mustChange = context.User.FindFirst("must_change_password")?.Value;
            if (string.Equals(mustChange, "true", StringComparison.OrdinalIgnoreCase))
            {
                var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

                // Dozwolone ścieżki dla użytkownika z wymuszoną zmianą hasła
                var isAllowed = path.EndsWith("/api/auth/change-password") ||
                                path.EndsWith("/api/auth/account");

                if (!isAllowed)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Wymagana jest zmiana hasła przed uzyskaniem dostępu do zasobów systemu.",
                        mustChangePassword = true
                    });
                    return;
                }
            }
        }

        await _next(context);
    }
}

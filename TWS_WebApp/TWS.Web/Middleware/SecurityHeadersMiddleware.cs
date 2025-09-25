using Microsoft.AspNetCore.Http;

namespace TWS.Web.Middleware
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
            context.Response.Headers.Add("X-Frame-Options", "DENY");
            context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
            context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-eval' https://embeds.every.org https://*.every.org https://js.stripe.com https://*.stripe.com https://www.paypal.com https://*.paypal.com https://www.paypalobjects.com https://*.paypalobjects.com https://cdnjs.cloudflare.com https://code.jquery.com; style-src 'self' 'unsafe-inline' https://embeds.every.org https://*.every.org https://fonts.googleapis.com https://cdnjs.cloudflare.com; img-src 'self' data: blob: https://embeds.every.org https://*.every.org https://www.paypal.com https://*.paypal.com https://q.stripe.com https://res.cloudinary.com https://placehold.co; font-src 'self' https://embeds.every.org https://*.every.org https://fonts.gstatic.com; frame-src https://embeds.every.org https://*.every.org https://js.stripe.com https://*.stripe.com https://www.paypal.com https://*.paypal.com; connect-src 'self' https://embeds.every.org https://*.every.org https://api.stripe.com https://*.stripe.com https://www.paypal.com https://*.paypal.com https://checkout.stripe.com;");

            await _next(context);
        }
    }
}
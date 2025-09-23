using System;
using System.Net;
using System.Threading.Tasks;

namespace TWS.Web.Middleware
{
	public class RequestCorrelationMiddleware
	{
		private readonly RequestDelegate _next;
		public RequestCorrelationMiddleware(RequestDelegate next) => _next = next;

		public async Task Invoke(HttpContext context)
		{
			// Use existing TraceIdentifier or create a new GUID-based correlation
			context.Items["CorrelationId"] = context.TraceIdentifier ?? Guid.NewGuid().ToString();
			await _next(context);
		}
	}
}

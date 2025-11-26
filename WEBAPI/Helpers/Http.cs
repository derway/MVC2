namespace WEBAPI.Helpers
{
    public static class TraceContext
    {
        public static string GetTraceId(HttpContext? context)
        {
            return context?.Items["TraceId"]?.ToString() ?? Guid.NewGuid().ToString();
        }
    }
    public class Http
    {
    }
}

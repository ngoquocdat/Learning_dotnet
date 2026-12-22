namespace Kanban.Web.Idempotency;

internal static class IdempotencyKey
{
    public static bool TryRead(HttpContext context, out string key)
    {
        key = context.Request.Headers["Idempotency-Key"].ToString();
        return key.Length is >= 1 and <= 128 && !string.IsNullOrWhiteSpace(key);
    }
}

namespace Zek.Extensions
{
    public static class AsyncExtensions
    {
        public static void RunSync(this Task task)
        {
            task.GetAwaiter().GetResult();
        }
        public static TResult RunSync<TResult>(this Task<TResult> task)
        {
            return task.GetAwaiter().GetResult();
        }
    }
}

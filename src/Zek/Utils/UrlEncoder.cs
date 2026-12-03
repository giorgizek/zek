using System.Buffers.Text;
using System.Text;

namespace Zek.Utils
{
    /// <summary>
    /// Encode and decode urls by Base64UrlEncode and Base64UrlDecode.
    /// This is not standard encoder and if you encode you should decode too.
    /// </summary>
    public static class UrlEncoder
    {
        public static string? Encode(string? code)
        {
            return string.IsNullOrEmpty(code)
                ? code
                : Base64Url.EncodeToString(Encoding.UTF8.GetBytes(code));
        }

        public static string? Decode(string? code)
        {
            if (string.IsNullOrEmpty(code))
                return code;

            var buffer = Base64Url.DecodeFromChars(code);
            var decoded = Encoding.UTF8.GetString(buffer, 0, buffer.Length);

            return decoded;
        }
    }
}

using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace PidginHost.Sdk.Api
{
    public sealed partial class SupportApi
    {
        // Django needs a Content-Length for the entire form. StreamContent
        // can calculate it directly only when the input supports seeking.
        private static async Task<HttpContent> UploadContentAsync(Stream input, CancellationToken cancellationToken)
        {
            if (input.CanSeek)
                return new StreamContent(input);

            using (input)
            using (var buffer = new MemoryStream())
            {
                await input.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                return new ByteArrayContent(buffer.GetBuffer(), 0, (int)buffer.Length);
            }
        }
    }
}

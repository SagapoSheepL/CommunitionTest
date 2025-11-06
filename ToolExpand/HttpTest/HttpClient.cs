using System.Net.Http.Headers;

namespace ToolExpand.HttpTest;

public class HttpClient(ILogShow log)
{
    public void Send(string url, byte[]? data, string method, string type, ICollection<(string Header, string Value)>? headers, ushort timeout)
    {
        try
        {
            using var client = new System.Net.Http.HttpClient();
            using var request = new HttpRequestMessage(new HttpMethod(method), url);
            if (headers is not null && headers.Count > 0)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Header, header.Value);
                }
            }
            if (data != null)
            {
                var content = new ByteArrayContent(data);
                if (!string.IsNullOrWhiteSpace(type))
                    content.Headers.ContentType = new MediaTypeHeaderValue(type);
                request.Content = content;
                log.LogInfo($"发送 {url} ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(data)}");
            }
            else if (!string.IsNullOrWhiteSpace(type))
            {
                request.Headers.TryAddWithoutValidation("Content-Type", type);
                log.LogInfo($"访问 {url}");
            }
            using var cts = new CancellationTokenSource(timeout);
            using var response = client.Send(request, cts.Token);
            response.Content.ReadAsByteArrayAsync().ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    log.LogWarning(t.Exception.Message);
                    return;
                }
                var reply = t.Result;
                log.LogInfo($"接收 {url} ->\nHEX : {BitConverter.ToString(reply)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(reply)}");
            });
        }
        catch (Exception e)
        {
            log.LogWarning(e.Message);
        }
    }
}
using EduShopTest.Data;
using OpenQA.Selenium;
using System.Collections.Concurrent;

namespace EduShopTest.Helpers
{
    // Observes browser API responses without sending requests or storing request bodies
    internal sealed class UiResponseObserver : IDisposable
    {
        private static int activeObservers;
        private readonly IWebDriver driver;
        private readonly INetwork network;
        private readonly string prefix;
        private readonly ConcurrentDictionary<string, string> methods = new();
        private readonly ConcurrentQueue<(string Path, string Method, int Status, string Body)> responses = new();
        private bool disposed;

        public UiResponseObserver(IWebDriver driver, string prefix)
        {
            this.driver = driver;
            this.prefix = prefix;
            network = driver.Manage().Network;
            network.NetworkRequestSent += OnRequest;
            network.NetworkResponseReceived += OnResponse;
            try
            {
                // Keep monitoring active until the last page observer is disposed
                if (activeObservers == 0)
                    network.StartMonitoring().GetAwaiter().GetResult();
                activeObservers++;
            }
            catch
            {
                network.NetworkRequestSent -= OnRequest;
                network.NetworkResponseReceived -= OnResponse;
                throw;
            }
        }

        private bool Matches(string? value, out Uri uri)
        {
            if (Uri.TryCreate(value, UriKind.Absolute, out var parsed)
                && parsed.GetLeftPart(UriPartial.Authority) == GlobalConstants.apiBaseUrl
                && parsed.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal))
            {
                uri = parsed;
                return true;
            }

            uri = null!;
            return false;
        }

        private void OnRequest(object? sender, NetworkRequestSentEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.RequestId) && !string.IsNullOrEmpty(e.RequestMethod) && Matches(e.RequestUrl, out _))
                methods[e.RequestId] = e.RequestMethod;
        }

        private void OnResponse(object? sender, NetworkResponseReceivedEventArgs e)
        {
            if (!Matches(e.ResponseUrl, out var uri))
                return;
            string? method = null;
            if (e.RequestId != null)
                methods.TryRemove(e.RequestId, out method);
            // Ignore CORS preflight responses when waiting for an application operation
            if (e.ResponseStatusCode == 204 || method == "OPTIONS")
                return;
            responses.Enqueue((uri.AbsolutePath, method ?? "", checked((int)e.ResponseStatusCode), e.ResponseBody ?? ""));
        }

        public void Clear()
        {
            while (responses.TryDequeue(out _))
            {
            }
        }

        public (int Status, string Body) WaitForResponse(string path, string? method = null)
        {
            (int Status, string Body)? result = null;
            CommonMethods.CreateFluentWait(driver).Until(_ =>
            {
                while (responses.TryDequeue(out var response))
                    if ((response.Path == path || (path.EndsWith('/') && response.Path.StartsWith(path, StringComparison.Ordinal)))
                        && (method == null || response.Method == method))
                    {
                        result = (response.Status, response.Body);
                        return true;
                    }

                return false;
            });
            return result!.Value;
        }

        public void Dispose()
        {
            if (disposed)
                return;
            disposed = true;
            network.NetworkRequestSent -= OnRequest;
            network.NetworkResponseReceived -= OnResponse;
            activeObservers--;
            if (activeObservers == 0)
                network.StopMonitoring().GetAwaiter().GetResult();
        }
    }
}

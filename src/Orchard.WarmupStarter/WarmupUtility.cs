using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;

namespace Orchard.WarmupStarter {
    public static class WarmupUtility {
        public static readonly string WarmupFilesPath = "App_Data/Warmup/";
        /// <summary>
        /// return true to put request on hold (until call to Signal()) - return false to allow pipeline to execute immediately
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="contentRootPath"></param>
        /// <returns></returns>
        public static bool DoBeginRequest(HttpContext httpContext, string contentRootPath) {
            // use the url as it was requested by the client
            // the real url might be different if it has been translated (proxy, load balancing, ...)
            var url = ToUrlString(httpContext.Request);
            var virtualFileCopy = WarmupUtility.EncodeUrl(url.Trim('/'));
            var warmupPath = Path.Combine(contentRootPath, WarmupFilesPath);
            var localCopy = Path.Combine(warmupPath, virtualFileCopy);

            if (File.Exists(localCopy)) {
                // result should not be cached, even on proxies
                httpContext.Response.Headers["Expires"] = DateTime.UtcNow.AddDays(-1).ToString("R");
                httpContext.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                httpContext.Response.Headers["Pragma"] = "no-cache";

                var fileBytes = File.ReadAllBytes(localCopy);
                httpContext.Response.Body.WriteAsync(fileBytes, 0, fileBytes.Length).GetAwaiter().GetResult();
                return true;
            }

            return false;
        }

        public static string ToUrlString(HttpRequest request) {
            return request.GetEncodedUrl();
        }

        public static string EncodeUrl(string url) {
            if (String.IsNullOrWhiteSpace(url)) {
                throw new ArgumentException("url can't be empty");
            }

            var sb = new StringBuilder();
            foreach (var c in url.ToLowerInvariant()) {
                // only accept alphanumeric chars
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')) {
                    sb.Append(c);
                }
                    // otherwise encode them in UTF8
                else {
                    sb.Append("_");
                    foreach (var b in Encoding.UTF8.GetBytes(new[] { c })) {
                        sb.Append(b.ToString("X"));
                    }
                }
            }

            return sb.ToString();
        }
    }
}

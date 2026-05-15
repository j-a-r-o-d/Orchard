using System;
using System.Configuration;
using Orchard.Environment.Extensions;

// Glimpse.Core.Extensibility.IRuntimePolicy / RuntimePolicy has no .NET 8.0 equivalent.
// WhitelistedIpAddressesSecurityPolicy is a no-op stub for compilation compatibility.
namespace Orchard.Glimpse.GlimpseExtensions {
    public class WhitelistedIpAddressesSecurityPolicy {
        // Previously implemented Glimpse IRuntimePolicy to restrict access by IP.
        // Glimpse 1.x has no .NET 8.0 equivalent. For IP-based access restriction
        // implement ASP.NET Core middleware or use IpSafeList middleware.
        public bool IsAllowed(string remoteIpAddress) {
            var whitelistedIpAddressesValue = ConfigurationManager.AppSettings["Orchard.Glimpse:WhitelistedIpAddresses"] ?? string.Empty;
            var whitelistedIpAddresses = whitelistedIpAddressesValue.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

            if (!whitelistedIpAddresses.Length.Equals(0)) {
                return Array.Exists(whitelistedIpAddresses, ip => ip == remoteIpAddress);
            }

            return true;
        }
    }
}

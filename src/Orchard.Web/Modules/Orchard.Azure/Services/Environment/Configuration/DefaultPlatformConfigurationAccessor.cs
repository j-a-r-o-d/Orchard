using System.Configuration;
using System;

namespace Orchard.Azure.Services.Environment.Configuration {

    /// <summary>
    /// Provides a default <c>IPlatformConfigurationAccessor</c> implementation that reads configuration settings
    /// from app settings and connection strings.
    /// </summary>
    /// <remarks>
    /// Settings are read first from app settings, then from connection strings.
    /// Both the tenant-specific name and the tenant-neutral name are checked within each configuration source
    /// before proceeding to the next one.
    /// </remarks>
    public class DefaultPlatformConfigurationAccessor : IPlatformConfigurationAccessor {

        public string GetSetting(string name, string tenant, string namePrefix = null) {
            var tenantName = String.Format("{0}:{1}{2}", tenant, namePrefix, name);
            var fallbackName = String.Format("{0}{1}", namePrefix, name);

            var appSettingValue = ConfigurationManager.AppSettings[tenantName] ?? ConfigurationManager.AppSettings[fallbackName];
            if (!String.IsNullOrEmpty(appSettingValue))
                return appSettingValue;

            var connectionStringValue = ConfigurationManager.ConnectionStrings[tenantName] ?? ConfigurationManager.ConnectionStrings[fallbackName];
            if (connectionStringValue != null)
                return connectionStringValue.ConnectionString;

            return null;
        }
    }
}

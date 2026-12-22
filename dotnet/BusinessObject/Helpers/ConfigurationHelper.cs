using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

namespace BusinessObject.Helpers
{
    public class ConfigurationHelper
    {
        public static AppConfig LoadConfiguration()
        {
            var configurationBuilder = new ConfigurationBuilder()
                .SetBasePath(Path.GetDirectoryName(typeof(ConfigurationHelper).Assembly.Location))
                .AddJsonFile("appsettings.businessobject.json", optional: false, reloadOnChange: true)
                // Cho phép override bằng biến môi trường (JwtSettings__SecretKey, ...)
                // để không phải lưu secret trong file cấu hình.
                .AddEnvironmentVariables();

            var configuration = configurationBuilder.Build();

            var appConfig = new AppConfig();
            configuration.Bind(appConfig);

            return appConfig;
        }
    }
}
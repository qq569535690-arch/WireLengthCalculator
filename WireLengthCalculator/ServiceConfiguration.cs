using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WireLengthCalculator.Cache;
using WireLengthCalculator.Calculators;
using WireLengthCalculator.Parsers;
using WireLengthCalculator.Utils;

namespace WireLengthCalculator
{
    /// <summary>
    /// 服务配置
    /// </summary>
    public static class ServiceConfiguration
    {
        /// <summary>
        /// 配置服务
        /// </summary>
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            // 配置日志
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            // 注册缓存管理器
            services.AddSingleton<ICacheManager, MemoryCacheManager>();

            // 注册数据解析器
            services.AddScoped<IDataParser, JsonDataParser>();

            // 注册线长计算器
            services.AddScoped<IWireLengthCalculator, Calculators.WireLengthCalculator>();

            // 注册走线策略 - 移除WiringChannelStrategy
            services.AddScoped<ManhattanWiringStrategy>();
            services.AddScoped<InstallBoardStrategy>();

            // 注册元件处理器
            services.AddScoped<ElementProcessor>();

            return services;
        }
    }
}
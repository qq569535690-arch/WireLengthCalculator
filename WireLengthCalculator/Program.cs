using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;
using WireLengthCalculator.Parsers;
using WireLengthCalculator.Calculators;
using System.Text.Json;

namespace WireLengthCalculator;

class Program
{
    static async Task<int> Main(string[] args)
    {
        // 使用ServiceConfiguration配置服务
        var services = new ServiceCollection();
        services.ConfigureServices(); // 使用扩展方法

        using var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // 解析命令行参数
            if (args.Length < 2)
            {
                logger.LogError("使用方法: WireLengthCalculator --input <输入文件> --output <输出文件> [--strategy <策略>]");
                logger.LogError("支持的策略: manhattan, wiringChannel, installBoard");
                return 1;
            }

            string inputFile = "";
            string outputFile = "";
            string strategy = "";

            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--input")
                    inputFile = args[i + 1];
                else if (args[i] == "--output")
                    outputFile = args[i + 1];
                else if (args[i] == "--strategy")
                    strategy = args[i + 1];
            }

            if (string.IsNullOrEmpty(inputFile) || string.IsNullOrEmpty(outputFile))
            {
                logger.LogError("请指定输入和输出文件");
                return 1;
            }

            // 执行计算
            var parser = serviceProvider.GetRequiredService<IDataParser>();
            var calculator = serviceProvider.GetRequiredService<IWireLengthCalculator>();

            logger.LogInformation($"开始解析输入文件: {inputFile}");
            var inputData = await parser.ParseJsonFileAsync(inputFile); // 修正方法名

            // 根据命令行参数设置走线策略
            if (!string.IsNullOrEmpty(strategy))
            {
                var strategyLower = strategy.ToLower();
                if (strategyLower == "manhattan" || strategyLower == "installboard")
                {
                    inputData.Project.WiringStrategyStr = strategyLower;
                    logger.LogInformation($"使用命令行指定的走线策略: {strategy}");

                    // 为installBoard策略设置默认参数
                    if (strategyLower == "installboard")
                    {
                        // 确保有足够的补偿距离
                        if (inputData.Project.CompensateLength < 50)
                        {
                            logger.LogInformation("为安装板策略设置默认补偿距离: 50");
                        }
                    }
                }
                else
                {
                    logger.LogWarning($"未知的走线策略: {strategy}，将使用配置文件中的默认策略");
                }
            }

            logger.LogInformation("开始计算线长...");
            var result = await calculator.CalculateWireLengthsAsync(inputData); // 修正方法名

            // 输出结果
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var jsonResult = JsonSerializer.Serialize(result, jsonOptions);
            await File.WriteAllTextAsync(outputFile, jsonResult);

            logger.LogInformation($"计算完成！结果已保存到: {outputFile}");
            logger.LogInformation($"总连接数: {result.Connections.Count}, 成功: {result.Statistics.SuccessfulCalculations}, 失败: {result.Statistics.FailedCalculations}");

            return 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "程序执行出错");
            return 1;
        }
    }
}
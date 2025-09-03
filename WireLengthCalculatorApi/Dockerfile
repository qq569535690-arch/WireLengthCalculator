# 构建阶段
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 这些路径现在是正确的，因为构建上下文是项目根目录
COPY ["WireLengthCalculatorApi/WireLengthCalculatorApi.csproj", "WireLengthCalculatorApi/"]
COPY ["WireLengthCalculator/WireLengthCalculator.csproj", "WireLengthCalculator/"]

RUN dotnet restore "WireLengthCalculatorApi/WireLengthCalculatorApi.csproj"

# 复制所有源代码
COPY . .

WORKDIR "/src/WireLengthCalculatorApi"
RUN dotnet build "WireLengthCalculatorApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WireLengthCalculatorApi.csproj" -c Release -o /app/publish

# 运行时阶段
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser
COPY --from=publish /app/publish .
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1
ENTRYPOINT ["dotnet", "WireLengthCalculatorApi.dll"]
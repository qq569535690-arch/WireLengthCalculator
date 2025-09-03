# 线长计算器 API (Wire Length Calculator API)

## 项目简介

这是一个基于 C# .NET 8 开发的线长计算 Web API 服务，用于计算电气连接的最短线长。该服务采用智能算法，根据元件位置自动判断最优的布线策略。

## 功能特性

- 智能布线策略自动判断（曼哈顿布线、安装板策略）
- JSON 格式输入输出
- Docker 容器化部署
- 健康检查端点
- RESTful API 设计
- 详细的错误处理和日志记录
- 简化的API接口，无需手动指定策略
- Nginx 反向代理支持
- 生产环境部署就绪

## 技术栈

- **后端框架**: ASP.NET Core 8.0
- **开发语言**: C# 12
- **容器化**: Docker + Docker Compose
- **反向代理**: Nginx
- **API 文档**: Swagger/OpenAPI
- **日志**: Microsoft.Extensions.Logging

##  生产环境访问

### 生产环境地址
- **健康检查**: `http://192.168.9.242/wirelength-api/WireLength/health`
- **线长计算**: `http://192.168.9.242/wirelength-api/WireLength/calculate`

### 生产环境使用示例

#### 健康检查
```bash
curl http://192.168.9.242/wirelength-api/WireLength/health
```

#### 线长计算
```bash
curl -X POST http://192.168.9.242/wirelength-api/WireLength/calculate \
  -H "Content-Type: application/json" \
  -d @input.json
```

## 快速开始

### 前置要求

- Docker Desktop
- Docker Compose

### 本地开发部署

1. **克隆项目**
```bash
# 将项目文件复制到本地目录
```

2. **启动服务**
```bash
# 在项目根目录执行
docker-compose up --build
```

3. **验证服务**
```bash
# 健康检查
curl http://localhost:8082/health
```

### 服务端点

#### 生产环境端点
| 端点 | 方法 | 描述 |
|------|------|------|
| `/wirelength-api/WireLength/health` | GET | 健康检查 |
| `/wirelength-api/WireLength/calculate` | POST | 线长计算 |

#### 本地开发端点
| 端点 | 方法 | 描述 | 访问地址 |
|------|------|------|----------|
| `/health` | GET | 健康检查 | http://localhost:8082/health |
| `/api/wirelength/calculate` | POST | 线长计算 | http://localhost:8082/api/wirelength/calculate |

## API 使用示例

### 健康检查

**生产环境:**
```bash
GET http://192.168.9.242/wirelength-api/WireLength/health
```

**本地开发:**
```bash
GET http://localhost:8082/health
```

**响应:**
```json
{
  "status": "Healthy",
  "service": "WireLengthCalculator",
  "version": "1.0.0",
  "timestamp": "2025-08-20T02:02:49.0498936Z"
}
```

### 线长计算

**生产环境:**
```bash
POST http://192.168.9.242/wirelength-api/WireLength/calculate
Content-Type: application/json
```

**本地开发:**
```bash
POST http://localhost:8082/api/wirelength/calculate
Content-Type: application/json
```

**请求体示例:**
```json
{
  "project": {
    "workDesignName": "我是有数据的这条",
    "frontBackDistance": "350",
    "installCabinetWidth": "692",
    "installCabinetHeight": "1800",
    "compensateLength": "200"
  },
  "connection": [
    {
      "id": "1",
      "seqNo": null,
      "srcInfo": "1A-AI1:1A",
      "srcWireEndTrmt": "Ferrule 8",
      "srcWiringDirection": "LT",
      "connTypeCode": null,
      "connColorOrNum": "OG",
      "connCrossSecArea": "1 mm²",
      "connCode": null,
      "tgtInfo": "IB-AI1-1:11",
      "tgtWiringDirection": "RT",
      "tgtWireEndTrmt": "cut",
      "srcPrintedText": "1A-AI1:1A / IB-AI1-1:11",
      "tgtPrintedText": "IB-AI1-1:11 / 1A-AI1:1A",
      "midPrintedText": "1A-AI1:1A / IB-AI1-1:11",
      "srcInstallMethod": "90°(正装)",
      "srcWireNumDirection": "正号",
      "tgtInstallMethod": "90°(正装)",
      "tgtWireNumDirection": "反号",
      "srcTerminal": null,
      "tgtTerminal": "MTL5573"
    }
  ],
  "partsLocation": [
    {
      "seqNo": "1",
      "textContent": "ZD1A ",
      "coordinateX": "1264.09999999999",
      "coordinateY": "2474.455",
      "direction": "0°",
      "pageDescription": "CCS02 2D布置图"
    }
  ],
  "partsInfo": [
    {
      "symbol": "AI",
      "component": "AI端子板",
      "streamType": "信号",
      "model": null,
      "dimensionsHeight": null,
      "dimensionsWidth": null,
      "flowDirection": "同",
      "terminalsHead": null,
      "terminalsTail": null
    }
  ]
}
```

**响应示例:**
```json
{
  "success": true,
  "data": {
    "IsSuccess": true,
    "Connections": [
      {
        "Id": "1",
        "Source": {
          "ElementName": "1A-AI1",
          "WiringDirection": "1A",
          "TerminalNumber": "",
          "LineNameDirection": ""
        },
        "Target": {
          "ElementName": "IB-AI1-1",
          "WiringDirection": "11",
          "TerminalNumber": "",
          "LineNameDirection": ""
        },
        "CalculatedLength": 1514,
        "CompensationLength": 0,
        "WireColorOrNumber": "OG",
        "CrossSectionArea": 1,
        "IsCalculated": true,
        "ErrorMessage": null
      }
    ]
  },
  "message": "操作成功",
  "timestamp": "2025-08-20T02:02:49.0498936Z"
}
```

## 开发说明

### 智能布线策略

系统会根据元件位置自动选择最优的布线策略：

1. **同板连接**
   - 当两个元件在同一安装板上时，使用曼哈顿距离计算
   - 计算两点间的直角路径最短距离
   - 适用于规则网格布局

2. **跨板连接**
   - 当两个元件分别在前视板和后视板上时，使用安装板策略
   - 自动加上前后板间距离（frontBackDistance）
   - 考虑安装板的物理约束和布线路径优化

3. **补偿长度处理**
   - 同板连接：如果计算长度小于230mm，先补到230mm再加补偿长度
   - 跨板连接：直接使用计算长度，不额外添加补偿

### 输入数据说明

- **project**: 项目配置信息
  - **workDesignName**: 工程设计名称
  - **frontBackDistance**: 前后板间距离
  - **installCabinetWidth**: 安装柜宽度
  - **installCabinetHeight**: 安装柜高度
  - **compensateLength**: 补偿长度

- **connection**: 连接信息数组
  - **id**: 连接唯一标识
  - **srcInfo**: 源端信息
  - **tgtInfo**: 目标端信息
  - **connColorOrNum**: 线缆颜色或编号
  - **connCrossSecArea**: 线缆截面积
  - 其他布线相关属性

- **partsLocation**: 元件位置信息数组
- **partsInfo**: 元件信息数组

### 响应数据说明

- **success**: API调用是否成功
- **data**: 包含计算结果的主要数据
  - **IsSuccess**: 整体计算是否成功
  - **Connections**: 连接计算结果数组
    - **Id**: 连接标识
    - **Source/Target**: 源端和目标端信息
    - **CalculatedLength**: 计算得出的线长
    - **CompensationLength**: 补偿长度
    - **IsCalculated**: 是否成功计算
    - **ErrorMessage**: 错误信息（如有）
- **message**: 响应消息
- **timestamp**: 响应时间戳

### 配置说明

- **本地端口**: 8082 (可在 docker-compose.yml 中修改)
- **生产端口**: 通过 Nginx 代理访问
- **环境**: Development (生产环境请修改为 Production)
- **日志**: 输出到 ./logs 目录

## 运维和监控

### A. 性能监控
- 监控API响应时间
- 检查服务器资源使用情况
- 设置日志轮转

### B. 备份和维护
- 定期备份input.json和output.json
- 监控Docker容器状态
- 准备更新部署流程

### C. 可选优化
- **批量处理**：如果需要处理多个文件
- **结果缓存**：对相同输入进行缓存
- **API文档**：生成Swagger文档
- **监控告警**：设置服务异常告警

## 故障排除

### 常见问题

1. **端口被占用**
```bash
# 修改 docker-compose.yml 中的端口映射
ports:
  - "8081:8080"  # 从当前的8082改为8081端口
  # 或者
  - "9000:8080"  # 改为9000端口
```

2. **计算失败**
   - 检查输入数据格式是否正确
   - 确认元件位置信息是否完整
   - 查看响应中的错误信息
   - 验证连接信息中的源端和目标端格式

3. **Docker 构建失败**
```bash
# 清理 Docker 缓存后重新构建
docker system prune -f
docker-compose up --build --force-recreate
```

4. **API 响应慢**
   - 检查输入数据量大小
   - 查看日志文件中的性能信息
   - 考虑分批处理大量连接

5. **生产环境访问问题**
   - 确认网络连通性：`ping 192.168.9.242`
   - 检查Nginx代理配置
   - 验证防火墙设置
   - 联系IT部门或全栈团队

### 日志查看

```bash
# 查看容器日志
docker-compose logs -f

# 查看本地日志文件
tail -f ./logs/app.log
```

## 开发环境设置

### 本地开发

1. **安装依赖**
   - .NET 8 SDK
   - Visual Studio 2022 或 VS Code

2. **运行项目**
```bash
# 进入 API 项目目录
cd WireLengthCalculatorApi

# 运行项目
dotnet run
```

3. **访问 Swagger 文档**
   - 开发环境: http://localhost:5000/swagger
   - Docker 环境: http://localhost:8082/swagger

### 测试

```bash
# 运行单元测试
dotnet test

# 使用示例数据测试（本地）
curl -X POST http://localhost:8082/api/wirelength/calculate \
  -H "Content-Type: application/json" \
  -d @input.json

# 使用示例数据测试（生产）
curl -X POST http://192.168.9.242/wirelength-api/WireLength/calculate \
  -H "Content-Type: application/json" \
  -d @input.json
```

##  项目状态总结

-  **核心功能**：线长计算算法
-  **API接口**：RESTful API
-  **容器化**：Docker部署
-  **生产环境**：服务器部署
-  **代理配置**：Nginx反向代理
-  **自动化**：Makefile部署脚本
-  **测试验证**：完整功能测试
-  **智能策略**：自动判断最优布线策略
-  **简化接口**：无需手动指定策略参数

## 版本历史

- **v1.0.0**: 初始版本，支持基础线长计算
- **v1.1.0**: 添加安装板策略支持
- **v1.2.0**: 移除布线通道策略，优化API响应格式
- **v2.0.0**: 移除strategy参数，实现智能策略自动判断，简化API接口
- **v2.1.0**: 生产环境部署，Nginx反向代理配置，完整功能验证

## 许可证

本项目采用 MIT 许可证。
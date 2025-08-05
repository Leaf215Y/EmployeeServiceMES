# MES MCP Server

基于Model Context Protocol (MCP) 的MES系统工具服务器，为扣子AI等智能体提供标准化的MES工具调用能力。

## 🎯 功能特性

- **标准MCP协议**: 完全符合MCP 2024-11-05规范
- **MES工具集成**: 提供生产订单、库存、BOM等查询工具
- **扣子AI兼容**: 专为扣子空间设计，支持自然语言工具调用
- **易于扩展**: 模块化设计，便于添加新的MES工具
- **完整日志**: 详细的请求响应日志，便于调试

## 🚀 快速开始

### 1. 启动服务

```bash
cd McpApi
dotnet run
```

服务将在 `http://localhost:5000` 启动

### 2. 查看API文档

访问 `http://localhost:5000` 查看Swagger文档

### 3. 健康检查

```bash
curl http://localhost:5000/api/mcp/health
```

### 4. 测试MCP协议

运行内置测试客户端：

```bash
dotnet run --project TestClient
```

## 📋 可用工具

### 1. 查询生产订单 (query_production_orders)

查询生产订单信息，支持按订单号、状态等条件筛选。

**参数:**
- `orderId` (可选): 生产订单编号
- `status` (可选): 订单状态 (待开始/进行中/已完成/已暂停)
- `pageSize` (可选): 每页记录数，默认10
- `pageIndex` (可选): 页码，默认1

**示例:**
```json
{
  "orderId": "PO20241201001",
  "status": "进行中"
}
```

### 2. 查询物料库存 (query_material_inventory)

查询物料库存信息，包括当前库存、可用库存等。

**参数:**
- `materialCode` (可选): 物料编码
- `materialName` (可选): 物料名称
- `warehouseCode` (可选): 仓库编码

### 3. 查询BOM信息 (query_bom_info)

查询产品的物料清单信息。

**参数:**
- `productCode` (必需): 产品编码
- `version` (可选): BOM版本号

### 4. 生成生产报表 (generate_production_report)

生成各类生产报表。

**参数:**
- `reportType` (必需): 报表类型 (daily/weekly/monthly)
- `startDate` (可选): 开始日期
- `endDate` (可选): 结束日期

## 🔧 配置说明

### appsettings.json

```json
{
  "MCP": {
    "ServerInfo": {
      "Name": "MES MCP Server",
      "Version": "1.0.0"
    }
  },
  "MESServices": {
    "BaseUrl": "http://localhost:5000",
    "Timeout": "00:00:30",
    "RetryCount": 3
  }
}
```

## 🌐 与扣子空间集成

### 1. 在扣子空间中添加MCP扩展

1. 打开扣子空间
2. 进入设置 → MCP扩展
3. 添加新的MCP服务器
4. 输入服务器地址: `http://your-server:5000/api/mcp`

### 2. 测试工具调用

在扣子空间中输入自然语言请求：

- "帮我查询订单PO001的状态"
- "查看物料MAT001的库存情况"
- "生成本月的生产报表"

## 🔍 MCP协议示例

### 初始化请求

```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "initialize",
  "params": {
    "protocolVersion": "2024-11-05",
    "capabilities": {
      "tools": { "listChanged": false }
    },
    "clientInfo": {
      "name": "Coze Space",
      "version": "1.0.0"
    }
  }
}
```

### 工具列表请求

```json
{
  "jsonrpc": "2.0",
  "id": 2,
  "method": "tools/list",
  "params": {}
}
```

### 工具调用请求

```json
{
  "jsonrpc": "2.0",
  "id": 3,
  "method": "tools/call",
  "params": {
    "name": "query_production_orders",
    "arguments": {
      "orderId": "PO001",
      "status": "进行中"
    }
  }
}
```

## 🛠️ 开发指南

### 添加新工具

1. 在 `MESToolService.cs` 中添加新方法
2. 在 `ToolInitializationService.cs` 中注册工具
3. 重启服务

### 自定义配置

修改 `appsettings.json` 中的配置项，支持热更新。

## 📝 日志

日志文件位置: `logs/mcpapi-{date}.txt`

日志级别可在配置文件中调整。

## 🔒 安全注意事项

- 生产环境请配置适当的认证机制
- 限制网络访问范围
- 定期更新依赖包

## 📞 技术支持

如有问题，请查看日志文件或联系开发团队。

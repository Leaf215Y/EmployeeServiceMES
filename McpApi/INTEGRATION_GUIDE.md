# McpApi 与 SqlsugarService 集成指南

## 🎯 概述

McpApi是一个基于Model Context Protocol (MCP)的微服务，专门为扣子AI等智能体提供标准化的MES工具调用能力。它作为SqlsugarService的MCP协议适配层，将MES功能暴露给AI智能体。

## 🏗️ 架构设计

```
扣子AI/智能体 → MCP协议 → McpApi → HTTP API → SqlsugarService → 数据库
```

## 🔧 配置说明

### 1. 端口配置
- **McpApi**: `http://localhost:5002`
- **SqlsugarService**: `http://localhost:5001` 
- **AuthService**: `http://localhost:5000`

### 2. 服务依赖关系
```
McpApi (5002) → SqlsugarService (5001) → AuthService (5000)
```

### 3. 配置文件修改

#### McpApi/appsettings.json
```json
{
  "MESServices": {
    "BaseUrl": "http://localhost:5001",
    "Timeout": "00:00:30",
    "RetryCount": 3,
    "ApiKey": "",
    "AuthEndpoint": "/api/auth/login"
  }
}
```

## 🚀 启动顺序

1. **启动AuthService** (端口5000)
```bash
cd AuthService.Api
dotnet run
```

2. **启动SqlsugarService** (端口5001)
```bash
cd SqlsugarService.API
dotnet run
```

3. **启动McpApi** (端口5002)
```bash
cd McpApi
dotnet run
```

## 🔗 API映射关系

| MCP工具名称 | McpApi方法 | SqlsugarService API |
|------------|-----------|-------------------|
| query_production_orders | QueryProductionOrdersAsync | /api/ProductionOrders |
| query_material_inventory | QueryMaterialInventoryAsync | /api/Materials/inventory |
| query_bom_info | QueryBOMInfoAsync | /api/BOM |
| generate_production_report | GenerateProductionReportAsync | /api/Reports/production |

## 🧪 测试验证

### 1. 健康检查
```bash
# 检查McpApi状态
curl http://localhost:5002/api/mcp/health

# 检查SqlsugarService连接
curl http://localhost:5002/api/mcp/info
```

### 2. MCP协议测试
```bash
cd McpApi
dotnet run --project TestClient
```

### 3. 扣子AI集成测试
1. 在扣子空间中添加MCP服务器
2. 服务器地址: `http://localhost:5002/api/mcp`
3. 测试自然语言指令: "查询生产订单PO001的状态"

## 🔒 安全配置

### 1. 认证集成
- McpApi通过HTTP客户端调用SqlsugarService
- 支持Bearer Token认证
- 配置ApiKey在appsettings.json中

### 2. CORS配置
- McpApi已配置允许所有来源（开发环境）
- 生产环境需要限制特定域名

## 📝 日志监控

### 日志文件位置
- McpApi: `McpApi/logs/mcpapi-{date}.txt`
- SqlsugarService: 控制台输出

### 关键日志事件
- MCP协议初始化
- 工具调用请求/响应
- API调用成功/失败
- 认证状态

## 🛠️ 故障排除

### 常见问题

1. **端口冲突**
   - 检查端口占用: `netstat -an | findstr :5002`
   - 修改launchSettings.json中的端口

2. **API调用失败**
   - 检查SqlsugarService是否启动
   - 验证BaseUrl配置是否正确
   - 查看日志文件中的错误信息

3. **MCP协议错误**
   - 使用TestClient验证协议实现
   - 检查JSON格式是否符合MCP规范

## 📈 性能优化

### 1. HTTP客户端配置
- 连接池复用
- 超时时间设置
- 重试机制

### 2. 缓存策略
- 工具列表缓存
- 频繁查询结果缓存

## 🔄 扩展开发

### 添加新的MES工具
1. 在`MESToolService.cs`中添加新方法
2. 在`ToolInitializationService.cs`中注册工具
3. 更新工具Schema定义
4. 添加对应的SqlsugarService API调用

### 示例：添加设备状态查询工具
```csharp
public async Task<MESToolResult> QueryDeviceStatusAsync(Dictionary<string, object> parameters)
{
    // 实现设备状态查询逻辑
}
```

## 📞 技术支持

如遇问题，请：
1. 查看相关日志文件
2. 验证服务启动顺序
3. 检查网络连接和端口配置
4. 联系开发团队获取支持

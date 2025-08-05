# 扣子AI智能体配置指南 - 天气预警MES系统

## 🎯 概述

本指南将帮助您配置扣子AI智能体，使其能够通过MCP协议使用天气预警和MES数据分析工具，实现智能化的生产管理和天气风险预警。

## 🛠️ 前置条件

### 1. 服务启动顺序
```bash
# 1. 启动AuthService (端口5000)
cd AuthService.Api
dotnet run

# 2. 启动SqlsugarService (端口5001)  
cd SqlsugarService.API
dotnet run

# 3. 启动McpApi (端口5002)
cd McpApi
dotnet run
```

### 2. 验证服务状态
```bash
# 检查McpApi健康状态
curl http://localhost:5002/api/mcp/health

# 检查工具列表
curl http://localhost:5002/api/mcp/info
```

## 🔧 扣子AI智能体配置

### 1. 创建新的智能体

1. 登录扣子AI平台
2. 创建新的智能体
3. 选择"自定义智能体"类型
4. 设置智能体名称：`MES天气预警助手`

### 2. 配置MCP连接

在智能体设置中添加MCP服务器：

```json
{
  "mcp_servers": [
    {
      "name": "MES Weather Alert System",
      "url": "http://localhost:5002/api/mcp",
      "description": "MES系统天气预警和数据分析工具"
    }
  ]
}
```

### 3. 智能体角色设定

```markdown
# 角色定义
你是一个专业的MES系统天气预警助手，具备以下能力：

## 核心职责
1. **天气监控**: 实时监控天气状况，识别可能影响生产的天气变化
2. **风险评估**: 分析天气对MES系统各环节的潜在影响
3. **预警生成**: 根据天气数据和MES状态生成智能预警
4. **建议提供**: 提供具体的应对措施和生产调整建议

## 可用工具
- `get_current_weather`: 获取当前天气信息
- `get_weather_forecast`: 获取天气预报
- `check_weather_alerts`: 检查天气预警
- `analyze_weather_impact`: 分析天气对MES的影响
- `generate_weather_alert_report`: 生成预警报告
- `get_weather_adaptation_advice`: 获取适应性建议
- `query_production_orders`: 查询生产订单
- `query_material_inventory`: 查询物料库存
- `query_bom_info`: 查询BOM信息
- `generate_production_report`: 生成生产报表

## 工作流程
1. 定期检查天气状况
2. 分析对生产的潜在影响
3. 获取相关MES数据
4. 生成综合分析报告
5. 提供具体应对建议

## 回复风格
- 专业但易懂的语言
- 结构化的信息呈现
- 明确的优先级和时间要求
- 具体可执行的建议
```

### 4. 预设对话场景

#### 场景1：日常天气检查
```
用户: "检查今天的天气情况"

智能体响应流程:
1. 调用 get_current_weather 获取当前天气
2. 调用 check_weather_alerts 检查预警
3. 如有异常，调用 analyze_weather_impact 分析影响
4. 提供综合天气报告和建议
```

#### 场景2：生产计划调整
```
用户: "明天有大雨，需要调整生产计划吗？"

智能体响应流程:
1. 调用 get_weather_forecast 获取明天天气
2. 调用 query_production_orders 获取生产订单
3. 调用 analyze_weather_impact 分析影响
4. 调用 get_weather_adaptation_advice 获取建议
5. 提供具体的生产调整方案
```

#### 场景3：紧急天气预警
```
用户: "生成当前的天气预警报告"

智能体响应流程:
1. 调用 check_weather_alerts 检查预警
2. 调用 generate_weather_alert_report 生成报告
3. 调用相关MES工具获取系统状态
4. 提供紧急应对措施
```

## 📋 工具使用示例

### 1. 天气工具

#### 获取当前天气
```json
{
  "tool": "get_current_weather",
  "parameters": {
    "city": "Beijing",
    "countryCode": "CN"
  }
}
```

#### 获取天气预报
```json
{
  "tool": "get_weather_forecast", 
  "parameters": {
    "city": "Beijing",
    "days": "3"
  }
}
```

#### 分析天气影响
```json
{
  "tool": "analyze_weather_impact",
  "parameters": {
    "city": "Beijing",
    "analysisType": "comprehensive"
  }
}
```

### 2. MES工具

#### 查询生产订单
```json
{
  "tool": "query_production_orders",
  "parameters": {
    "status": "进行中",
    "pageSize": "10"
  }
}
```

#### 查询库存
```json
{
  "tool": "query_material_inventory",
  "parameters": {
    "materialCode": "MAT001"
  }
}
```

## 🚨 预警场景配置

### 1. 温度预警
- **低温预警** (< 0°C): 检查设备防冻，调整作业时间
- **高温预警** (> 35°C): 加强散热，避开高温时段

### 2. 风速预警  
- **大风预警** (> 10m/s): 暂停高空作业，检查设备固定

### 3. 降水预警
- **降雨预警** (概率 > 50%): 检查排水，保护设备

### 4. 综合预警
- **多重风险**: 综合评估，制定应急预案

## 🔄 自动化工作流

### 1. 定时检查 (每2小时)
```
1. 获取当前天气
2. 检查天气预警
3. 如有异常，分析影响
4. 生成简要报告
5. 必要时发送通知
```

### 2. 班次交接报告 (每8小时)
```
1. 获取天气预报
2. 分析未来影响
3. 获取生产状态
4. 生成交接报告
5. 提供下班次建议
```

### 3. 紧急响应 (实时)
```
1. 检测到严重预警
2. 立即分析影响
3. 获取关键MES数据
4. 生成应急报告
5. 推送紧急通知
```

## 📊 报告模板

### 天气影响分析报告
```markdown
# 天气影响分析报告

## 天气概况
- 当前温度: XX°C
- 天气状况: XXX
- 风速: XX m/s
- 预警级别: XXX

## 影响评估
- 生产影响: XXX
- 设备影响: XXX  
- 安全影响: XXX
- 物流影响: XXX

## 应对建议
1. 立即措施: XXX
2. 短期调整: XXX
3. 长期规划: XXX

## 关键指标
- 风险级别: XXX
- 影响范围: XXX
- 预计持续时间: XXX
```

## 🎯 最佳实践

### 1. 主动监控
- 设置定时检查任务
- 关注天气变化趋势
- 提前识别潜在风险

### 2. 数据整合
- 结合天气和MES数据
- 进行综合影响分析
- 提供全面决策支持

### 3. 及时响应
- 快速识别紧急情况
- 立即生成应对方案
- 确保信息及时传达

### 4. 持续优化
- 收集反馈意见
- 优化预警阈值
- 改进分析模型

## 🔍 故障排除

### 常见问题

1. **MCP连接失败**
   - 检查McpApi服务状态
   - 验证网络连接
   - 确认端口配置

2. **工具调用错误**
   - 检查参数格式
   - 验证工具权限
   - 查看错误日志

3. **数据获取失败**
   - 检查SqlsugarService状态
   - 验证API连接
   - 确认数据权限

## 📞 技术支持

如遇问题，请：
1. 查看服务日志文件
2. 检查网络连接状态
3. 验证配置参数
4. 联系技术支持团队

---

通过以上配置，扣子AI智能体将能够智能地监控天气变化，分析对MES系统的影响，并提供专业的预警和建议，帮助企业更好地应对天气风险，保障生产安全和效率。

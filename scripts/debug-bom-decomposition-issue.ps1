# 调试BOM分解问题的PowerShell脚本
# 用于诊断为什么分解后生产工单表中没有数据

param(
    [string]$BaseUrl = "http://localhost:5000",
    [string]$ProductionPlanId = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
)

Write-Host "=== 调试BOM分解问题 ===" -ForegroundColor Green
Write-Host "生产计划ID: $ProductionPlanId" -ForegroundColor Yellow

# 调试函数
function Debug-BomDecomposition {
    param(
        [string]$Url,
        [string]$Description
    )
    
    Write-Host "`n调试: $Description" -ForegroundColor Cyan
    Write-Host "URL: $Url" -ForegroundColor Gray
    
    try {
        $headers = @{
            "Content-Type" = "application/json"
        }
        
        $response = Invoke-RestMethod -Uri $Url -Method Get -Headers $headers -TimeoutSec 30
        
        if ($response.isSuc) {
            Write-Host "✅ 调试成功" -ForegroundColor Green
            Show-DebugInfo $response.data
        } else {
            Write-Host "❌ 调试失败: $($response.message)" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "❌ 请求失败: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# 显示调试信息
function Show-DebugInfo {
    param(
        [object]$Data
    )
    
    Write-Host "调试信息分析：" -ForegroundColor Yellow
    
    if ($Data.Steps -and $Data.Steps.Count -gt 0) {
        foreach ($step in $Data.Steps) {
            Write-Host "`n步骤: $($step.Step)" -ForegroundColor Cyan
            Write-Host "状态: $($step.Status)" -ForegroundColor $(if($step.Status -eq "成功") { "Green" } else { "Red" })
            
            if ($step.Data) {
                Show-StepData $step.Data
            }
        }
    }
}

# 显示步骤数据
function Show-StepData {
    param(
        [object]$Data
    )
    
    if ($Data.PlanName) {
        Write-Host "  计划名称: $($Data.PlanName)" -ForegroundColor White
        Write-Host "  BOM ID: $($Data.BomId)" -ForegroundColor White
        Write-Host "  状态: $($Data.Status)" -ForegroundColor White
        Write-Host "  计划数量: $($Data.PlanQuantity)" -ForegroundColor White
    }
    
    if ($Data.TotalBomItems) {
        Write-Host "  BOM项目总数: $($Data.TotalBomItems)" -ForegroundColor White
        if ($Data.BomItems -and $Data.BomItems.Count -gt 0) {
            foreach ($item in $Data.BomItems) {
                Write-Host "    - ID: $($item.Id), 物料ID: $($item.MaterialId), 数量: $($item.Quantity)" -ForegroundColor Gray
            }
        }
    }
    
    if ($Data.TotalMaterials) {
        Write-Host "  物料总数: $($Data.TotalMaterials)" -ForegroundColor White
        if ($Data.Materials -and $Data.Materials.Count -gt 0) {
            foreach ($material in $Data.Materials) {
                Write-Host "    - $($material.MaterialName) (类型: $($material.MaterialType), 值: $($material.MaterialTypeValue))" -ForegroundColor Gray
            }
        }
    }
    
    if ($Data.TotalNodes) {
        Write-Host "  树节点总数: $($Data.TotalNodes)" -ForegroundColor White
        if ($Data.TreeNodes -and $Data.TreeNodes.Count -gt 0) {
            foreach ($node in $Data.TreeNodes) {
                Write-Host "    - $($node.MaterialName) (类型: $($node.MaterialType), 值: $($node.MaterialTypeValue), 层级: $($node.Level))" -ForegroundColor Gray
            }
        }
    }
    
    if ($Data.TotalItems) {
        Write-Host "  分解项目总数: $($Data.TotalItems)" -ForegroundColor White
        Write-Host "  产品项目数: $($Data.ProductItems)" -ForegroundColor White
        Write-Host "  物料项目数: $($Data.MaterialItems)" -ForegroundColor White
        if ($Data.Items -and $Data.Items.Count -gt 0) {
            foreach ($item in $Data.Items) {
                Write-Host "    - $($item.MaterialName) (类型: $($item.MaterialType), 数量: $($item.RequiredQuantity))" -ForegroundColor Gray
            }
        }
    }
    
    if ($Data.TotalOrders) {
        Write-Host "  生成工单总数: $($Data.TotalOrders)" -ForegroundColor White
        if ($Data.Orders -and $Data.Orders.Count -gt 0) {
            foreach ($order in $Data.Orders) {
                Write-Host "    - $($order.OrderName) (编号: $($order.OrderNumber), 产品: $($order.ProductName))" -ForegroundColor Gray
            }
        }
    }
}

# 执行调试
try {
    Write-Host "=== 开始调试BOM分解问题 ===" -ForegroundColor Cyan
    
    # 1. 调试分解过程
    Debug-BomDecomposition -Url "$BaseUrl/api/BomDecomposition/debug/$ProductionPlanId" -Description "调试BOM分解过程"
    
    # 2. 预览分解结果
    Debug-BomDecomposition -Url "$BaseUrl/api/BomDecomposition/preview/$ProductionPlanId" -Description "预览分解结果"
    
    # 3. 获取分解状态
    Debug-BomDecomposition -Url "$BaseUrl/api/BomDecomposition/status/$ProductionPlanId" -Description "获取分解状态"
    
} catch {
    Write-Host "调试过程中发生错误：$($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== 调试完成 ===" -ForegroundColor Green
Write-Host ""
Write-Host "可能的问题原因：" -ForegroundColor Yellow
Write-Host "1. BOM中没有Product类型的物料" -ForegroundColor White
Write-Host "2. 物料类型设置不正确" -ForegroundColor White
Write-Host "3. BOM数据结构有问题" -ForegroundColor White
Write-Host "4. 生产计划状态不正确" -ForegroundColor White
Write-Host "5. 数据库连接或权限问题" -ForegroundColor White
Write-Host ""
Write-Host "解决方案：" -ForegroundColor Yellow
Write-Host "1. 检查BOM中的物料类型是否为Product(2)" -ForegroundColor White
Write-Host "2. 确保生产计划状态为未分解(0)" -ForegroundColor White
Write-Host "3. 验证BOM数据结构完整性" -ForegroundColor White
Write-Host "4. 检查数据库连接和权限" -ForegroundColor White 
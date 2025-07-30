# 调试当前BOM数据结构的PowerShell脚本
# 用于分析现有的BOM数据，找出子BOM没有展开的原因

param(
    [string]$BaseUrl = "http://localhost:5000",
    [string]$BomId = "9690a4a8-168d-4a11-866c-c280330e107b"
)

Write-Host "=== 调试当前BOM数据结构 ===" -ForegroundColor Green
Write-Host "BOM ID: $BomId" -ForegroundColor Cyan

# 测试函数
function Test-ApiEndpoint {
    param(
        [string]$Url,
        [string]$Description
    )
    
    Write-Host "`n测试: $Description" -ForegroundColor Yellow
    Write-Host "URL: $Url" -ForegroundColor Gray
    
    try {
        $response = Invoke-RestMethod -Uri $Url -Method Get -ContentType "application/json" -TimeoutSec 30
        
        if ($response.isSuc) {
            Write-Host "✅ 成功" -ForegroundColor Green
            return $response.data
        } else {
            Write-Host "❌ 失败: $($response.message)" -ForegroundColor Red
            return $null
        }
    }
    catch {
        Write-Host "❌ 请求失败: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# 测试各个接口
try {
    Write-Host "=== 基础数据检查 ===" -ForegroundColor Cyan
    # 1. 检查BOM数据是否存在
    $checkResult = Test-ApiEndpoint -Url "$BaseUrl/api/ProductionPlans/check-bom-data" -Description "检查BOM数据是否存在"
    
    Write-Host "`n=== 结构分析 ===" -ForegroundColor Cyan
    # 2. 测试BOM结构
    $structureResult = Test-ApiEndpoint -Url "$BaseUrl/api/ProductionPlans/test-bom-structure/$BomId" -Description "测试BOM结构"
    
    # 3. 详细分析BOM结构
    $analyzeResult = Test-ApiEndpoint -Url "$BaseUrl/api/ProductionPlans/analyze-bom-structure/$BomId" -Description "详细分析BOM结构"
    
    Write-Host "`n=== 树形数据检查 ===" -ForegroundColor Cyan
    # 4. 获取BOM树形
    $treeResult = Test-ApiEndpoint -Url "$BaseUrl/api/ProductionPlans/bom-tree/$BomId" -Description "获取BOM树形"
    
    if ($treeResult) {
        Write-Host "树形结构分析：" -ForegroundColor Yellow
        AnalyzeTreeStructure $treeResult
    }
    
} catch {
    Write-Host "测试过程中发生错误：$($_.Exception.Message)" -ForegroundColor Red
}

# 分析树形结构
function AnalyzeTreeStructure {
    param(
        [array]$Nodes,
        [int]$Level = 0
    )
    
    foreach ($node in $Nodes) {
        $indent = "  " * $Level
        $nodeInfo = "$($node.name)"
        
        # 添加详细信息
        $details = @()
        if ($node.productName) { $details += "产品: $($node.productName)" }
        if ($node.materialName) { $details += "物料: $($node.materialName)" }
        if ($node.nodeType) { $details += "类型: $($node.nodeType)" }
        if ($node.quantity) { $details += "用量: $($node.quantity) $($node.unit)" }
        
        $nodeInfo += " ($($details -join ', '))"
        
        if ($node.children -and $node.children.Count -gt 0) {
            $nodeInfo += " [子节点: $($node.children.Count)]"
        } else {
            $nodeInfo += " [无子节点]"
        }
        
        Write-Host "$indent- $nodeInfo" -ForegroundColor White
        
        if ($node.children -and $node.children.Count -gt 0) {
            AnalyzeTreeStructure $node.children ($Level + 1)
        }
    }
}

Write-Host "`n=== 调试完成 ===" -ForegroundColor Green
Write-Host ""
Write-Host "分析结果说明：" -ForegroundColor Cyan
Write-Host "1. 如果BOM项目数为1，说明只有根节点，没有子节点" -ForegroundColor White
Write-Host "2. 如果物料类型不是Product，说明没有子BOM" -ForegroundColor White
Write-Host "3. 如果产品名称和物料名称不匹配，说明数据结构可能有问题" -ForegroundColor White
Write-Host "4. 如果找到产品类型物料但没有子BOM，说明缺少子BOM定义" -ForegroundColor White
Write-Host ""
Write-Host "建议解决方案：" -ForegroundColor Yellow
Write-Host "1. 检查BOM项目数据，确保有子节点" -ForegroundColor White
Write-Host "2. 检查物料类型，确保子BOM的物料类型为Product" -ForegroundColor White
Write-Host "3. 检查BomInfo表，确保子BOM有对应的定义" -ForegroundColor White
Write-Host "4. 使用测试数据脚本插入完整的子BOM测试数据" -ForegroundColor White 
-- 更新所有动态API端点，将认证要求设置为false
-- 这样就可以无需认证访问这些端点

UPDATE "DynamicApiEndpoints" 
SET "RequireAuthentication" = false, 
    "UpdatedAt" = NOW()
WHERE "PathTemplate" LIKE '/api/dynamic/%';

-- 查看更新结果
SELECT "Id", "Name", "PathTemplate", "Method", "RequireAuthentication", "IsEnabled"
FROM "DynamicApiEndpoints" 
WHERE "PathTemplate" LIKE '/api/dynamic/%'
ORDER BY "PathTemplate";

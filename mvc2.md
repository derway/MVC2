
# 安裝 EF CORE 
1
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
2
dotnet add package Microsoft.EntityFrameworkCore.Tools
3
dotnet add package Microsoft.EntityFrameworkCore.Design

# 安裝 Serilog
dotnet add package Serilog.AspNetCore


## db first, 建立 \Models\db\MvcDbContext.cs 和 全部table的 .cs 

 dotnet ef dbcontext scaffold "Server=localhost;Database=mvc;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models/Db --context-dir Models/Db --context MvcDbContext --use-database-names --no-onconfiguring

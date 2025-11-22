using Projects;

var builder = DistributedApplication.CreateBuilder(args);

// 添加MSSQL数据库服务
var mssql = builder.AddSqlServer("mssql")
    .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
    .WithEnvironment("ACCEPT_EULA", "Y")
    .WithEnvironment("MSSQL_PID", "Express")
    .WithEnvironment("MSSQL_SA_PASSWORD", "Cz18972621866!@#")
    .WithDataVolume()
    .WithEndpoint(1433);

// 创建数据库
var db = mssql.AddDatabase("EveryRecordDb");

// 添加Web API项目并配置数据库连接
var project = builder.AddProject<EveryRecord_Http>("webapi")
    .WaitFor(db);

builder
    .Build()
    .Run();
@echo off
REM Build and run contract tests

dotnet build SimpleMicroservice.Tests/SimpleMicroservice.Tests.csproj
if %errorlevel% neq 0 exit /b %errorlevel%
dotnet test SimpleMicroservice.Tests/SimpleMicroservice.Tests.csproj

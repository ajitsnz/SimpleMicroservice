@echo off
REM Build the API and test projects

dotnet build SimpleMicroservice/SimpleMicroservice.csproj
if %errorlevel% neq 0 exit /b %errorlevel%
dotnet build SimpleMicroservice.Tests/SimpleMicroservice.Tests.csproj
if %errorlevel% neq 0 exit /b %errorlevel%
echo Build completed.

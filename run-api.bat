@echo off
REM Build and run the API

dotnet build SimpleMicroservice/SimpleMicroservice.csproj
if %errorlevel% neq 0 exit /b %errorlevel%
dotnet run --project SimpleMicroservice/SimpleMicroservice.csproj

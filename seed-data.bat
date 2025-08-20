@echo off
REM Seed the API with sample data using curl

curl -X POST http://localhost:5161/items/seed -H "Content-Type: application/json"
echo.
echo Seed data request sent to http://localhost:5161/items/seed

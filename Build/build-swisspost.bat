@echo off

dotnet --version

dotnet tool restore

dotnet cake build.cake --canton=SwissPost

pause
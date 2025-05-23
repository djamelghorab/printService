@echo off

dotnet --version

dotnet tool restore

dotnet cake build.cake --canton=SwissPost
dotnet cake build.cake --canton=BS
dotnet cake build.cake --canton=GR
dotnet cake build.cake --canton=TG

pause

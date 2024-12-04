@echo off

dotnet --version

dotnet tool restore

dotnet cake swisspost-build.cake --canton=SwissPost
dotnet cake swisspost-build.cake --canton=BS
dotnet cake swisspost-build.cake --canton=GR
dotnet cake swisspost-build.cake --canton=TG

pause

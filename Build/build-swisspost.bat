@echo off

dotnet --version

dotnet tool restore

dotnet cake build.cake --target=Start
dotnet cake build.cake --canton=SwissPost
dotnet cake build.cake --target=End

pause
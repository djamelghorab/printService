@echo off

dotnet --version

dotnet tool restore

dotnet cake build.cake

pause
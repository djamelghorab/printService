@echo off

dotnet --version

dotnet tool restore

dotnet cake download-dependencies.cake

pause
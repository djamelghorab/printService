@echo off

dotnet --version

dotnet tool restore

dotnet cake install-build.cake

pause
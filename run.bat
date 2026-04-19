@echo off
chcp 65001 > nul
echo تشغيل Word Formatter...
dotnet run --project src\WordFormatter.UI\WordFormatter.UI.csproj --configuration Debug

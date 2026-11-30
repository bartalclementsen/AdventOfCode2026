@echo off
rem Advent of Code 2026 helper. Usage: aoc help
dotnet run --project "%~dp0src\AdventOfCode2026.Cli" -c Release -- %*

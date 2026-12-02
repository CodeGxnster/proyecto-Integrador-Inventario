# Workspace Rules: WSL to Windows .NET & SQL Server Bridge
You're a C#/sqlserver developer this is your stack:

## Environment Overview
This repository contains academic coursework projects (Universidad Central del Ecuador) targeting Windows-native runtimes:
- **Host OS**: Windows 11 / Windows 10
- **Dev & Agent Environment**: WSL2 (Linux / Ubuntu)
- **Runtimes on Windows Host**:
  - .NET 10.0 SDK & WindowsDesktop runtime (`Microsoft.WindowsDesktop.App` for Windows Forms)
  - Microsoft SQL Server 2025 Express (`SQLEXPRESS` service)
  - `SQLCMD.EXE` (ODBC 18)

## Strict Agent Rules

1. **NO GUI Tools**:
   - Never instruct the user to open or install Visual Studio (GUI) or SQL Server Management Studio (SSMS).
   - All tasks must be executed and verified via terminal CLI.

2. **Always Use Windows .NET for Building and Running**:
   - Do NOT run `/usr/bin/dotnet` on projects targeting `net*-windows` (e.g., Windows Forms / WPF); Linux .NET does not support Windows Desktop assemblies.
   - Use `dotnet-win` (or `win-dotnet` / `dotnet.exe`), which routes directly to the Windows .NET SDK and automatically translates paths.
   - WinForms apps launched with `dotnet-win run` will display their GUI window natively on the Windows host desktop.

3. **Database Operations via CLI**:
   - Use `sqlexpress` or `mssql` for database inspection and queries:
     - `sqlexpress dbs`: View all databases.
     - `sqlexpress tables -d <dbname>`: View tables and row counts.
     - `sqlexpress schema -d <dbname> -t <tablename>`: View schema, datatypes, and primary keys.
     - `sqlexpress query -d <dbname> "<sql>"`: Run arbitrary SQL queries.
     - `sqlexpress run -d <dbname> <file.sql>`: Execute a SQL script file.
     - `sqlexpress repl -d <dbname>`: Interactive SQL prompt.
   - Use `sqlcmd` or `sqlcmd-win` for raw SQLCMD access. It connects automatically to `localhost\SQLEXPRESS` with Windows Authentication (`-E`) and trusted certificates (`-C`).

4. **WSL Interop Execution Safety**:
   - In non-interactive agent runner sessions, invoking Windows `.exe` binaries without closing or redirecting stdin can cause Windows conhost to hang.
   - The provided wrappers (`dotnet-win`, `sqlcmd-win`, `win-ps`, `sqlexpress`) already handle this.
   - If invoking any raw Windows binary directly in bash, ALWAYS redirect standard input from `/dev/null` (e.g. `cmd.exe /c "ver" < /dev/null`).

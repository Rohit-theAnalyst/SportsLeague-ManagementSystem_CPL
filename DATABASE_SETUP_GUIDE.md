# SQL Server Connection Setup Guide

## Issue
The application was failing to connect to SQL Server with error: "A network-related or instance-specific error occurred while establishing a connection to SQL Server."

## Root Cause
The connection string was hardcoded to a specific machine instance: `LTIN708327\SQLEXPRESS` which doesn't exist in your current environment.

## Solution Applied

### 1. Updated Connection String
Changed `appsettings.json` from:
```
"DefaultConnection": "Server=LTIN708327\\SQLEXPRESS;Database=CPLDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

To:
```
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=CPLDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

The dot (`.`) represents the local machine, which will work on any computer.

### 2. Prerequisites - Ensure SQL Server is Installed

**Option A: Using SQL Server Express (Recommended)**
1. Download SQL Server Express from: https://www.microsoft.com/en-us/sql-server/sql-server-express
2. Run the installer and select "SQLEXPRESS" as the instance name during installation
3. Ensure the SQL Server service is running (Services.msc → SQL Server (SQLEXPRESS))

**Option B: Using LocalDB (Alternative)**
If you prefer LocalDB, the connection string is already configured:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CPLDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 3. Create the Database

Run one of these commands in Package Manager Console:

```
Update-Database
```

Or using .NET CLI:
```
dotnet ef database update
```

### 4. Verify Connection

- Ensure SQL Server (SQLEXPRESS) service is running
- Check Windows Firewall allows SQL Server traffic
- Verify you have Windows Authentication enabled

### 5. If Issues Persist

Check these settings:
1. **Start SQL Server Service:**
   - Press Windows + R
   - Type: `services.msc`
   - Find "SQL Server (SQLEXPRESS)"
   - Right-click → Start

2. **Verify Instance Name:**
   - Open SQL Server Management Studio
   - Check the server name shown
   - Use that in the connection string

3. **Enable Remote Connections (if applicable):**
   - Open SQL Server Configuration Manager
   - Expand "SQL Server Network Configuration"
   - Ensure "Named Pipes" and "TCP/IP" are enabled

## Connection String Variations

For different scenarios, use:

| Scenario | Connection String |
|----------|-------------------|
| Local SQL Server Express | `Server=.\\SQLEXPRESS;Database=CPLDB;...` |
| Local SQL Server (default) | `Server=.;Database=CPLDB;...` |
| LocalDB | `Server=(localdb)\\mssqllocaldb;Database=CPLDB;...` |
| Remote Server | `Server=ServerName;Database=CPLDB;User Id=sa;Password=YourPassword;` |

## Additional Changes Made

- Added exception handling in `TeamsController.Index()` to gracefully handle connection errors
- Updated error messages to guide users when database connectivity fails

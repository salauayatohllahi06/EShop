# Setting Environment Variables - Platform Guide

## Overview

For production deployment on Render, you need to set the `ConnectionStrings__DefaultConnection` environment variable. This guide shows you exactly where and how.

---

## Render Dashboard (Recommended for Production)

This is the official way to set environment variables for Render Web Services.

### Steps:

1. **Go to Render Dashboard**: https://dashboard.render.com
2. **Select your Web Service** (EShop application)
3. **Click "Environment"** in the left sidebar
4. **Click "Add Environment Variable"**
5. **Enter the following**:
   - **Key**: `ConnectionStrings__DefaultConnection`
   - **Value**: `postgresql://user:password@internal-host:port/database`
	 - Use the **Internal Database URL** from your PostgreSQL instance
6. **Click "Save changes"**
7. **Click "Deploy"** or restart the service

### Example:
```
Key: ConnectionStrings__DefaultConnection
Value: postgresql://admin:MyP@ssw0rd!@postgres-123.internal:5432/eshop_db
```

---

## Why `ConnectionStrings__DefaultConnection`?

The double underscore (`__`) syntax is used because:

- In ASP.NET Core, nested configuration keys use `:` (colon) in code
- Environment variables can't contain colons on many systems
- ASP.NET Core automatically converts `__` to `:` when reading environment variables
- So: `ConnectionStrings__DefaultConnection` = `ConnectionStrings:DefaultConnection`

---

## Local Development (Windows)

If you want to test with environment variables locally (not recommended - use user secrets instead):

### PowerShell:
```powershell
# Set for current session only
$env:ConnectionStrings__DefaultConnection = "postgresql://user:password@host:5432/database"

# Run application
dotnet run
```

### Command Prompt (cmd.exe):
```cmd
REM Set for current session only
set ConnectionStrings__DefaultConnection=postgresql://user:password@host:5432/database

REM Run application
dotnet run
```

### Permanent (not recommended for local dev):
```powershell
# Set permanently for user (requires admin and restart)
[Environment]::SetEnvironmentVariable(
	"ConnectionStrings__DefaultConnection",
	"postgresql://user:password@host:5432/database",
	"User"
)
```

**⚠️ NOT RECOMMENDED**: Permanently setting credentials in environment variables stores them in the Windows registry. Use `.NET User Secrets` instead (see QUICKSTART.md).

---

## Local Development (Linux/macOS)

If you want to test with environment variables locally (not recommended - use user secrets instead):

### Bash/Zsh (Current session only):
```bash
export ConnectionStrings__DefaultConnection="postgresql://user:password@host:5432/database"
dotnet run
```

### Bash/Zsh (Persistent - add to ~/.bashrc or ~/.zshrc):
```bash
echo 'export ConnectionStrings__DefaultConnection="postgresql://user:password@host:5432/database"' >> ~/.bashrc
source ~/.bashrc
dotnet run
```

**⚠️ NOT RECOMMENDED**: Storing credentials in shell profile files is a security risk. Use `.NET User Secrets` instead (see QUICKSTART.md).

---

## Docker (If using Docker locally):

In your Dockerfile:
```dockerfile
# Set at build time (not recommended)
ENV ConnectionStrings__DefaultConnection="postgresql://user:password@host:5432/database"
```

Or use docker-compose:
```yaml
version: '3.8'
services:
  eshop:
	image: eshop:latest
	environment:
	  ConnectionStrings__DefaultConnection: "postgresql://user:password@host:5432/database"
```

---

## Configuration Priority (What Gets Used)

The application reads configuration in this order (last value wins):

1. `appsettings.json` (defaults)
2. `appsettings.Development.json` (development-specific)
3. User Secrets (local development only - `.gitignore`d)
4. Environment Variables
5. Command-line arguments

**Result**: Environment variables override everything except command-line arguments.

---

## Verification

### Check Current Value:

#### On Render Dashboard:
1. Web Service → Environment
2. Look for `ConnectionStrings__DefaultConnection`
3. Value is partially masked for security

#### Locally (Windows PowerShell):
```powershell
$env:ConnectionStrings__DefaultConnection
```

#### Locally (Linux/macOS Bash):
```bash
echo $ConnectionStrings__DefaultConnection
```

#### In Application Code (Advanced):
```csharp
var connString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
Console.WriteLine($"Connection String: {connString}");
```

---

## Common Mistakes

❌ **WRONG**: Using single underscore
```
ConnectionStrings_DefaultConnection  ← This won't work
```

✅ **CORRECT**: Using double underscore
```
ConnectionStrings__DefaultConnection  ← This is correct
```

❌ **WRONG**: Using colon (doesn't work in most environments)
```
ConnectionStrings:DefaultConnection  ← Won't work as environment variable
```

✅ **CORRECT**: Double underscore converts to colon automatically
```
ConnectionStrings__DefaultConnection  ← Automatically becomes ConnectionStrings:DefaultConnection
```

---

## Render-Specific Notes

### Important: Use Internal URL in Production

| Environment | URL Type | Example |
|---|---|---|
| Local Dev | External | `postgresql://user:pass@postgres-123.render-postgres.com:5432/db` |
| Render Production | Internal | `postgresql://user:pass@postgres-123.internal:5432/db` |

**Why?**
- **External URL**: For connecting from outside Render (local machine)
- **Internal URL**: For connecting from within Render network (faster, more secure, no internet traffic)

Your Web Service should use the **Internal URL** for production.

---

## Render Environment Variable GUI

In Render Dashboard:

```
┌─────────────────────────────────────────┐
│ Environment Variables                   │
├─────────────────────────────────────────┤
│ Key                      Value            │
│ ┌──────────────────────┬────────────────┐│
│ │ConnectionStrings__   │postgresql://...││
│ │DefaultConnection     │                ││
│ └──────────────────────┴────────────────┘│
│                                          │
│ [+ Add Environment Variable] [Save]     │
└─────────────────────────────────────────┘
```

---

## Troubleshooting

### "Cannot read environment variable"
- Check key name is exactly: `ConnectionStrings__DefaultConnection`
- Note the double underscore (`__`)
- Key is case-sensitive in some systems

### "Still using appsettings.json value"
- Verify environment variable is actually set
- Check environment variable priority (see above)
- Restart application to load new environment variables

### "Connection string looks wrong"
- Verify it starts with `postgresql://`
- Check URL format: `postgresql://user:password@host:port/database`
- Verify special characters are properly escaped

---

## See Also

- [DATABASE_CONFIGURATION.md](DATABASE_CONFIGURATION.md) - Detailed configuration guide
- [QUICKSTART.md](QUICKSTART.md) - Quick start for local setup
- [TESTING.md](TESTING.md) - How to verify configuration works
- [Render Documentation](https://render.com/docs)
- [ASP.NET Core Configuration](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration)

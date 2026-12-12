# ASP.NET Core EShop - Render PostgreSQL Configuration Guide

This guide explains how to configure your EShop application to connect to Render PostgreSQL both locally and in production.

## Overview

The application now supports:
- ✅ **Local Development**: Using .NET User Secrets with Render's External Database URL
- ✅ **Production (Render)**: Using environment variables with Render's Internal Database URL
- ✅ **Connection String Conversion**: Automatic conversion from Render's PostgreSQL URL format to Npgsql format
- ✅ **No Hardcoded Credentials**: All secrets are managed through user secrets or environment variables
- ✅ **Automatic Migrations & Seeding**: Database is configured and seeded on application startup

---

## Part 1: Local Development Setup

### Step 1: Get Your Render External Database URL

1. Go to [Render Dashboard](https://dashboard.render.com)
2. Click on your PostgreSQL instance
3. Copy the **External Database URL** (looks like: `postgresql://user:password@host:port/database`)
4. Keep this URL secure - it contains your database credentials

### Step 2: Store the Connection String in User Secrets

User Secrets are stored locally on your machine and are **never committed to git**.

#### Using Command Line (Recommended):

```bash
cd E-Shop

# Initialize user secrets (one-time setup)
dotnet user-secrets init

# Set the connection string with your Render External URL
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://user:password@host:port/database"
```

#### Using Visual Studio GUI:

1. Right-click the **E-Shop** project in Solution Explorer
2. Select **Manage User Secrets**
3. This opens `secrets.json` - add:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "postgresql://user:password@host:port/database"
  }
}
```

4. Save the file

### Step 3: Verify the Configuration

The application will:
1. ✅ Read the connection string from user secrets
2. ✅ Automatically convert it from Render's URL format to Npgsql format
3. ✅ Run database migrations (if any)
4. ✅ Seed the Admin user and roles

Run the application:
```bash
dotnet run
```

If successful, you'll see the application start and the database will be automatically configured.

---

## Part 2: Production Setup (Render)

### Step 1: Get Your Render Internal Database URL

1. Go to [Render Dashboard](https://dashboard.render.com)
2. Click on your PostgreSQL instance
3. Copy the **Internal Database URL** (looks like: `postgresql://user:password@internal-host:port/database`)
4. The Internal URL is for services within Render's network (more secure & faster)

### Step 2: Configure Environment Variable on Render

For your Render Web Service:

1. Go to [Render Dashboard](https://dashboard.render.com)
2. Click on your **Web Service** (EShop application)
3. Go to **Environment** tab
4. Add a new environment variable:
   - **Key**: `ConnectionStrings__DefaultConnection`
   - **Value**: Paste your **Internal Database URL** (from Step 1)
5. Click **Deploy** or restart the service

**Why `ConnectionStrings__DefaultConnection`?**
- In ASP.NET Core, double underscores (`__`) are used to represent nested configuration keys
- `ConnectionStrings__DefaultConnection` = `ConnectionStrings:DefaultConnection` in JSON
- Render automatically converts this to the correct configuration hierarchy

### Step 3: Verify Production Setup

After deployment:
1. Check Render logs for successful database connection
2. Verify the Admin user was created
3. Test login with your admin credentials

---

## Connection String Formats

### Render PostgreSQL URL Format (External)
```
postgresql://user:password@host:port/database
```
- Used for **local development** (connecting from outside Render's network)
- Example: `postgresql://admin:MyP@ssw0rd!@postgres-123.render-postgres.com:5432/eshop_db`

### Render PostgreSQL URL Format (Internal)
```
postgresql://user:password@internal-host:port/database
```
- Used for **production** (connecting from within Render's network)
- Example: `postgresql://admin:MyP@ssw0rd!@postgres-123.internal:5432/eshop_db`

### Npgsql Connection String Format
```
Server=host;Port=port;Database=database;User Id=user;Password=password;SSL Mode=Require;Trust Server Certificate=true
```
- This is the standard format that the application uses internally
- **Automatic conversion happens in `ConnectionStringConverter.cs`**
- You don't need to manually create this format

---

## Troubleshooting

### "No connection could be made because the target machine actively refused it"

**Cause**: The database URL is incorrect or the database is not running.

**Solution**:
1. Verify your Render External Database URL is correct
2. Check user secrets: `dotnet user-secrets list`
3. Ensure your Render database is running (green status in Render Dashboard)
4. Try with a fresh connection: `dotnet user-secrets remove "ConnectionStrings:DefaultConnection"` then set it again

### "Failed to authenticate user"

**Cause**: The username or password in the connection string is incorrect.

**Solution**:
1. Go to Render Dashboard → PostgreSQL instance
2. Click **Credentials** tab
3. Verify the username and password in your External Database URL match
4. Update the user secret with the correct credentials

### Admin user not seeding

**Cause**: Database connection was successful but seeding failed.

**Solution**:
1. Check the application logs for specific error messages
2. Verify admin credentials are configured: `dotnet user-secrets list`
3. Ensure the database has the required tables (should be created by migrations)

### SSL/TLS Certificate Errors

**Cause**: Render uses SSL/TLS for database connections.

**Solution**:
- The `ConnectionStringConverter` automatically adds `SSL Mode=Require;Trust Server Certificate=true`
- If you still get SSL errors, check your Render database security settings

---

## Security Best Practices

✅ **DO**:
- Use user secrets for local development
- Use environment variables for production
- Never commit credentials to git
- Rotate database passwords regularly
- Use strong, unique passwords for database access

❌ **DON'T**:
- Hardcode connection strings in source code
- Commit `secrets.json` to git (it's in `.gitignore`)
- Share connection strings via email or chat
- Use the same password for local and production databases

---

## Project Configuration Files

### `appsettings.json` (Committed to Git)
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=localhost;Database=EShop;User Id=postgres;Password=YOUR_LOCAL_PASSWORD;"
  },
  // ... other settings
}
```
- **This is a placeholder** for local testing with a local PostgreSQL instance
- When you use user secrets, it overrides this file
- Use this if you have a local PostgreSQL instance running on your machine

### User Secrets (`secrets.json` - NOT committed)
- Stored in: `%APPDATA%\Microsoft\UserSecrets\{project-id}\secrets.json` (Windows)
- Stores your Render External Database URL locally
- Overrides `appsettings.json`

### Render Environment Variables
- Set via Render Dashboard
- Uses Render's Internal Database URL
- Used in production only

---

## How the Configuration Hierarchy Works

When the application starts, it reads configuration in this order (later values override earlier ones):

1. `appsettings.json` (defaults)
2. `appsettings.{Environment}.json` (environment-specific)
3. User Secrets (local development only - `.gitignore`d)
4. Environment Variables (production on Render)
5. Command-line arguments (if provided)

The first valid `DefaultConnection` value wins!

---

## Summary

| Environment | Configuration Method | Connection URL Type | Example Location |
|---|---|---|---|
| **Local Dev** | User Secrets | External (postgresql://) | `%APPDATA%\Microsoft\UserSecrets\{id}\secrets.json` |
| **Production** | Environment Variable | Internal (postgresql://) | Render Dashboard → Web Service → Environment |
| **Local Testing** | appsettings.json | Standard Npgsql format | `E-Shop\appsettings.json` |

---

## Next Steps

1. ✅ Set up user secrets with your Render External Database URL
2. ✅ Run the application locally: `dotnet run`
3. ✅ Verify database migrations and seeding complete
4. ✅ Test login with admin account
5. ✅ Set up environment variable on Render with Internal Database URL
6. ✅ Deploy to Render and verify connection works

For more information, see:
- [Render PostgreSQL Documentation](https://render.com/docs/databases)
- [ASP.NET Core Configuration](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration)
- [Npgsql Connection Strings](https://www.npgsql.org/doc/connection-string-parameters.html)

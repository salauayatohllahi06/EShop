# Quick Setup Guide - Local Development

## TL;DR - Get Running in 2 Minutes

### 1. Get Your Render External Database URL
- Go to [Render Dashboard](https://dashboard.render.com)
- Click your PostgreSQL instance
- Copy the **External Database URL**

### 2. Store in User Secrets
```bash
cd E-Shop
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://user:password@host:port/database"
```

### 3. Run the Application
```bash
dotnet run
```

✅ Done! Database will auto-migrate and seed with admin user.

---

## For Render Production Setup

### 1. Get Your Render Internal Database URL
- Go to [Render Dashboard](https://dashboard.render.com)
- Click your PostgreSQL instance
- Copy the **Internal Database URL**

### 2. Set Environment Variable on Render
1. Go to your Web Service
2. Settings → Environment Variables
3. Add: `ConnectionStrings__DefaultConnection` = `{Internal Database URL}`
4. Save and deploy

---

## Common Commands

```bash
# View all user secrets
dotnet user-secrets list

# Update connection string
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://..."

# Remove connection string
dotnet user-secrets remove "ConnectionStrings:DefaultConnection"

# Clear all secrets
dotnet user-secrets clear
```

---

## Verify It Works

After running `dotnet run`, you should see:
- ✅ Application starts successfully
- ✅ Database connection established
- ✅ Migrations applied (no errors)
- ✅ Admin user seeded (if first run)
- ✅ No connection refused errors

Navigate to: http://localhost:5000 (or port shown in console)

# Configuration Quick Reference Card

## 🚀 Setup Commands (Copy & Paste)

### Local Development Setup
```bash
# Step 1: Navigate to project
cd E-Shop

# Step 2: Initialize user secrets (one-time)
dotnet user-secrets init

# Step 3: Set your Render External Database URL
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://USERNAME:PASSWORD@HOST:PORT/DATABASE"

# Step 4: Run the application
dotnet run

# Step 5: Open browser
# Navigate to http://localhost:5000 (or port shown in console)
```

### Render Production Setup
```
1. Go to: https://dashboard.render.com
2. Click your Web Service (EShop)
3. Click "Environment" tab
4. Add Environment Variable:
   - Key: ConnectionStrings__DefaultConnection
   - Value: postgresql://USERNAME:PASSWORD@HOST:PORT/DATABASE
5. Click "Save changes"
6. Click "Deploy" to restart with new configuration
```

---

## 🔄 Key Differences: Local vs Production

| Item | Local Development | Render Production |
|---|---|---|
| **Database URL Type** | External | Internal |
| **Configuration Source** | User Secrets | Environment Variables |
| **Storage Location** | Local machine | Render Dashboard |
| **Command** | `dotnet user-secrets set ...` | Render UI or API |
| **Environment Variable** | Not needed | `ConnectionStrings__DefaultConnection` |
| **Example URL** | `postgresql://user:pass@postgres-123.render-postgres.com:5432/db` | `postgresql://user:pass@postgres-123.internal:5432/db` |

---

## 🛠️ Common Tasks

### View Current Connection String (Local)
```bash
dotnet user-secrets list
```

### Update Connection String (Local)
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://..."
```

### Remove Connection String (Local)
```bash
dotnet user-secrets remove "ConnectionStrings:DefaultConnection"
```

### Clear All Secrets (Local)
```bash
dotnet user-secrets clear
```

### View Render Environment Variables
1. Render Dashboard → Web Service
2. Settings → Environment Variables
3. Look for `ConnectionStrings__DefaultConnection`

---

## 📊 Connection String Formats Reference

### Render PostgreSQL URL (What You Get from Render Dashboard)
```
postgresql://admin:MyPassword123!@postgres-123.render-postgres.com:5432/eshop_production
				│                    │                                  │      │
			username         hostname/IP address              port  database name
```

### Npgsql Format (Automatically Converted)
```
Server=postgres-123.render-postgres.com;Port=5432;Database=eshop_production;User Id=admin;Password=MyPassword123!;SSL Mode=Require;Trust Server Certificate=true
```

### Format Components
| Part | Example | Required |
|---|---|---|
| Scheme | `postgresql://` | Yes (indicates URL format) |
| Username | `admin` | Yes |
| Password | `MyPassword123!` | Yes |
| Host | `postgres-123.render-postgres.com` | Yes |
| Port | `5432` | No (defaults to 5432) |
| Database | `eshop_production` | Yes |

---

## ✅ Verification Checklist

### After Setting Up Local Configuration
- [ ] `dotnet user-secrets list` shows your connection string
- [ ] `dotnet run` starts application
- [ ] No "Connection refused" errors in console
- [ ] Application shows "Now listening on: http://localhost:XXXX"
- [ ] Database migrations completed (no errors in logs)
- [ ] Admin role created successfully
- [ ] Can navigate to http://localhost:5000

### After Deploying to Render
- [ ] Environment variable set in Render Dashboard
- [ ] Deploy is showing green status
- [ ] Check Render logs for successful connection
- [ ] No authentication errors in logs
- [ ] Admin user seeding completed
- [ ] Can access application URL and login

---

## 🆘 Troubleshooting Quick Fixes

| Error | Cause | Fix |
|---|---|---|
| `"Connection string not configured"` | No connection string set | Run: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://..."` |
| `"refused connection"` | Database offline or wrong URL | Check Render dashboard: is DB running? |
| `"failed to authenticate"` | Wrong username/password | Verify credentials in Render → PostgreSQL → Credentials |
| `"database does not exist"` | Wrong database name | Check database name in Render dashboard URL |
| `"timeout"` | Network connectivity issue | Check firewall; verify Render database is running |
| `"User secrets not found"` | Not initialized | Run: `dotnet user-secrets init` |

---

## 📍 Where to Find Everything

### Local Files
```
C:\Users\{Username}\AppData\Microsoft\UserSecrets\{project-id}\secrets.json
├─ Contains: Your Render External Database URL
├─ Access: Run "dotnet user-secrets list" to view
├─ Security: Local machine only, encrypted
└─ Note: DO NOT SHARE THIS FILE
```

### Render Dashboard
```
https://dashboard.render.com
├─ PostgreSQL Instance
│  ├─ Credentials Tab: Username, password
│  ├─ Info Tab: Host, port
│  └─ Connections Tab: External & Internal URLs
├─ Web Service
│  └─ Environment: ConnectionStrings__DefaultConnection variable
└─ Logs: View connection and seeding messages
```

### Project Files
```
E-Shop\
├─ Program.cs: Connection setup code (updated)
├─ Data\ConnectionStringConverter.cs: URL conversion (new)
├─ DATABASE_CONFIGURATION.md: Full guide
├─ QUICKSTART.md: 2-minute setup
├─ ENVIRONMENT_VARIABLES.md: Env var details
├─ TESTING.md: Verification procedures
├─ ARCHITECTURE.md: Diagrams
└─ IMPLEMENTATION.md: What was changed
```

---

## 🔐 Security Reminders

✅ **DO:**
- Use user secrets for local development
- Use environment variables for production
- Rotate database passwords periodically
- Keep credentials out of source code
- Review .gitignore includes secrets.json

❌ **DON'T:**
- Hardcode connection strings
- Commit credentials to git
- Share credentials via chat/email
- Use same password locally and production
- Store credentials in environment (Windows registry)

---

## 🔗 External URLs

| Resource | Purpose | Link |
|---|---|---|
| Render Dashboard | Manage database & app | https://dashboard.render.com |
| ASP.NET Config Docs | Configuration system | https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration |
| Npgsql Docs | PostgreSQL driver | https://www.npgsql.org |
| User Secrets | ASP.NET secrets | https://docs.microsoft.com/en-us/aspnet/core/security/app-secrets |
| Render Docs | Render platform | https://render.com/docs |

---

## 📞 Getting Help

### If Setup Isn't Working

1. **Check Render Dashboard**
   - PostgreSQL instance: Is it running? (green status)
   - Database credentials: Are they correct?
   - Connection URLs: Are they in Render dashboard?

2. **Verify Local Configuration**
   - `dotnet user-secrets list` → See your stored URL
   - Check format: Should start with `postgresql://`
   - Special characters escaped? (!, @, etc.)

3. **Check Application Logs**
   - Local: Console output from `dotnet run`
   - Production: Render dashboard → Logs tab

4. **Review Documentation**
   - Start with: QUICKSTART.md (2 min overview)
   - Then: DATABASE_CONFIGURATION.md (full details)
   - Specific issue: TESTING.md or ENVIRONMENT_VARIABLES.md

---

## ✨ What Happened Behind the Scenes

✅ **Created**: `ConnectionStringConverter.cs`
- Automatically converts between formats
- No manual conversion needed

✅ **Updated**: `Program.cs`
- Calls converter on startup
- Everything else unchanged

✅ **Added**: `.gitignore`
- Protects secrets from accidental commits

✅ **Created**: 5 Documentation Files
- QUICKSTART.md, DATABASE_CONFIGURATION.md, ENVIRONMENT_VARIABLES.md, TESTING.md, ARCHITECTURE.md, IMPLEMENTATION.md

---

## 🎯 Success Indicators

You'll know it's working when:

✅ Local Development
- Application starts without errors
- Console shows: "Now listening on: http://localhost:XXXX"
- Can navigate to application and see login page
- Can login with admin credentials
- Database is responsive and seeded

✅ Render Production
- Deployment shows green status
- Logs show successful database connection
- Logs show Identity seeding completed
- Application responds to requests
- Admin login works

---

## 🚨 Emergency Reset (If Needed)

If you need to completely reset your local configuration:

```bash
# Clear all user secrets
dotnet user-secrets clear

# Reinitialize
dotnet user-secrets init

# Set connection string again
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://..."

# Try running again
dotnet run
```

---

## 📚 Documentation Map

```
START HERE
	│
	├─► QUICKSTART.md (2 min read)
	│   "I just want to get running"
	│
	├─► DATABASE_CONFIGURATION.md (Full details)
	│   "I want to understand everything"
	│
	├─► ENVIRONMENT_VARIABLES.md (Render specific)
	│   "How do I set up Render?"
	│
	├─► TESTING.md (Verification)
	│   "How do I verify it works?"
	│
	└─► ARCHITECTURE.md (Diagrams)
		"Show me how it works"
```

---

## 🎓 Key Takeaways

1. **Local**: Use Render's **External** URL with **User Secrets**
2. **Production**: Use Render's **Internal** URL with **Environment Variables**
3. **Format**: Application automatically converts `postgresql://` → Npgsql format
4. **Security**: Never hardcode credentials or commit to git
5. **Verification**: Check logs and use test procedures in TESTING.md

---

**Last Updated**: 2026-12-12  
**Version**: 1.0  
**Status**: Ready for use ✅

# Configuration Architecture Diagram

## Configuration Flow: Local Development

```
┌─────────────────────────────────────────────────────────────────────┐
│                   APPLICATION STARTUP (dotnet run)                  │
└─────────────────────────────────────────────────────────────────────┘
								  │
								  ▼
					┌──────────────────────────┐
					│  Read Configuration      │
					│  (Priority Order)        │
					└──────────────────────────┘
								  │
				┌─────────────────┼─────────────────┐
				│                 │                 │
				▼                 ▼                 ▼
		┌──────────────┐  ┌──────────────┐  ┌──────────────┐
		│ 1. appsettings.json (defaults) │  │ 2. User Secrets │
		│ Database=localhost│           │
		│                   │           │  │ postgresql://user:pass│
		│                   │           │  │ @render-host:port/db  │
		└──────────────┘  └──────────────┘  └──────────────┘
								  │
						┌─────────┘
						│ User Secrets WIN
						▼
				┌──────────────────────┐
				│ Connection String    │
				│ postgresql://...     │
				│ (Render URL Format)  │
				└──────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ ConnectionStringConverter│
				│ .ConvertToNpgsqlFormat() │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Npgsql Connection String │
				│ Server=host;Port=5432;  │
				│ Database=db;User Id=usr;│
				│ Password=pwd             │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ DbContext Configuration  │
				│ options.UseNpgsql()      │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Database Connection      │
				│ ✅ Success!              │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Run Migrations           │
				│ Create/Update Schema     │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Seed Identity Data       │
				│ Create Admin Role/User   │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Application Running      │
				│ Ready to serve requests  │
				└──────────────────────────┘
```

---

## Configuration Flow: Render Production

```
┌─────────────────────────────────────────────────────────────────────┐
│              RENDER WEB SERVICE STARTUP                              │
└─────────────────────────────────────────────────────────────────────┘
								  │
								  ▼
					┌──────────────────────────┐
					│  Read Configuration      │
					│  (Priority Order)        │
					└──────────────────────────┘
								  │
		┌──────────────┬──────────────────┬─────────────────┐
		│              │                  │                 │
		▼              ▼                  ▼                 ▼
┌──────────────┐ ┌───────────────┐ ┌──────────────┐ ┌──────────────┐
│appsettings. │ │appsettings.   │ │No User       │ │Environment   │
│json          │ │Production.json│ │Secrets       │ │Variables ◄───┼─── Set in
│(defaults)    │ │(prod override)│ │(production) │ │              │   Render
└──────────────┘ └───────────────┘ └──────────────┘ └──────────────┘  Dashboard
		│              │                  │                 │
		└──────────────┴──────────────────┴─────────────────┘
								  │
						┌─────────┘
						│ Environment Variables WIN
						▼
				┌──────────────────────────────┐
				│ ConnectionStrings__          │
				│ DefaultConnection            │
				│ postgresql://user:pass       │
				│ @postgres-123.internal:5432/ │
				│ eshop_db                     │
				│ (Render Internal URL)        │
				└──────────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ ConnectionStringConverter│
				│ .ConvertToNpgsqlFormat() │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────────┐
				│ Npgsql Connection String     │
				│ Server=postgres-123.internal;│
				│ Port=5432;Database=eshop_db;│
				│ User Id=user;Password=pwd;  │
				│ SSL Mode=Require;...         │
				└──────────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ DbContext Configuration  │
				│ options.UseNpgsql()      │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────────┐
				│ Internal Database Connection │
				│ ✅ Success! (via Render net)│
				└──────────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Run Migrations           │
				│ Create/Update Schema     │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Seed Identity Data       │
				│ Create Admin Role/User   │
				└──────────────────────────┘
						│
						▼
				┌──────────────────────────┐
				│ Render Web Service Ready │
				│ Listening on port 10000  │
				└──────────────────────────┘
```

---

## Connection String Transformation

### Input: Render PostgreSQL URL (External)
```
postgresql://admin:MyP@ssw0rd!@postgres-123.render-postgres.com:5432/eshop_db
```

### Processing: ConnectionStringConverter
```
Parse URL:
├─ Scheme: postgresql
├─ User: admin
├─ Password: MyP@ssw0rd!
├─ Host: postgres-123.render-postgres.com
├─ Port: 5432
├─ Database: eshop_db
└─ Build Npgsql format with SSL/TLS settings
```

### Output: Npgsql Connection String
```
Server=postgres-123.render-postgres.com;Port=5432;Database=eshop_db;User Id=admin;Password=MyP@ssw0rd!;SSL Mode=Require;Trust Server Certificate=true
```

---

## Configuration File Hierarchy (Local Development)

```
Priority (Higher = Wins)
│
│  5. Command-line arguments        (dotnet run --key=value)
│     (not typically used)
│
│  4. Environment Variables         ($env:ConnectionStrings__DefaultConnection)
│     (can override user secrets)
│
│  3. User Secrets ◄─── RECOMMENDED FOR LOCAL DEV
│     (.gitignored, ~/...secrets.json)
│
│  2. appsettings.Development.json  (empty in this project)
│     (environment-specific defaults)
│
│  1. appsettings.json ◄─── DEFAULTS ONLY
│     (committed to git, placeholder values)
└─

RESULT: First valid value found, starting from top
```

---

## Configuration File Hierarchy (Render Production)

```
Priority (Higher = Wins)
│
│  4. Environment Variables ◄─── SET IN RENDER DASHBOARD
│     (ConnectionStrings__DefaultConnection)
│
│  3. No User Secrets (not in production environment)
│     (only available locally)
│
│  2. appsettings.Development.json  (not loaded in production)
│     (only loaded in Development environment)
│
│  1. appsettings.json ◄─── DEFAULTS ONLY
│     (committed to git, placeholder values)
└─

RESULT: Environment variable is used in production
```

---

## Connection URLs by Environment

```
┌────────────┬──────────────────────────┬────────────────────────────┐
│ Environment│ URL Type                 │ Example                    │
├────────────┼──────────────────────────┼────────────────────────────┤
│ Local Dev  │ Render External URL      │ postgresql://user:pass@    │
│            │ (from outside Render)    │ postgres-123.render-...    │
│            │                          │ com:5432/eshop_db          │
├────────────┼──────────────────────────┼────────────────────────────┤
│ Render     │ Render Internal URL      │ postgresql://user:pass@    │
│ Production │ (from within Render)     │ postgres-123.internal:5432/│
│            │                          │ eshop_db                   │
├────────────┼──────────────────────────┼────────────────────────────┤
│ Local      │ Local Npgsql Format      │ Server=localhost;Database= │
│ Local DB   │ (if running locally)     │ EShop;User Id=postgres;... │
└────────────┴──────────────────────────┴────────────────────────────┘
```

---

## Secret Management Strategy

```
┌─────────────────────────────────────────────────────────────────┐
│                     NEVER                                       │
│        Hardcode credentials in source code                      │
│        Commit secrets to git                                    │
│        Share credentials via email/chat                         │
└─────────────────────────────────────────────────────────────────┘

							▼

┌──────────────────────────────────────────────────────────────────┐
│                    LOCAL DEVELOPMENT                            │
├──────────────────────────────────────────────────────────────────┤
│ ✅ Use .NET User Secrets (dotnet user-secrets set ...)          │
│    └─ Stored: %APPDATA%\Microsoft\UserSecrets\{id}\secrets.json │
│    └─ Not committed to git (.gitignored)                        │
│    └─ Encrypted by operating system                            │
│    └─ Secure & convenient                                       │
└──────────────────────────────────────────────────────────────────┘

							▼

┌──────────────────────────────────────────────────────────────────┐
│                 RENDER PRODUCTION                               │
├──────────────────────────────────────────────────────────────────┤
│ ✅ Use Environment Variables (Render Dashboard → Environment)   │
│    └─ Stored: Render's encrypted secret storage                 │
│    └─ Not visible in logs                                       │
│    └─ Not visible in source code                                │
│    └─ Encrypted at rest & in transit                            │
└──────────────────────────────────────────────────────────────────┘
```

---

## Application Startup Sequence

```
1. WebApplication.CreateBuilder()
   └─ Load configuration from appsettings.json

2. GetConnectionString("DefaultConnection")
   └─ Read from: appsettings.json (or overrides)

3. Validate connection string
   └─ Throw error if null/empty

4. ConvertToNpgsqlFormat()
   └─ Transform postgresql:// URL to Npgsql format

5. AddDbContext<ApplicationDbContext>()
   └─ Configure Entity Framework Core
   └─ Set connection string

6. app.Build()
   └─ Create application instance

7. CreateScope() → IdentitySeeder.SeedAsync()
   └─ Connect to database
   └─ Create roles (Admin, Customer)
   └─ Create admin user
   └─ Assign admin role

8. app.Run()
   └─ Start listening for HTTP requests
   └─ Application is now ready
```

---

## File Locations (Windows)

```
C:\Users\{Username}\
├─ AppData\
│  └─ Microsoft\
│     └─ UserSecrets\
│        └─ {project-guid}\
│           └─ secrets.json  ◄─── User Secrets stored here
│                               (NOT committed to git)
│
└─ OneDrive\Desktop\E-Shop-backup\
   └─ E-Shop\
	  ├─ appsettings.json  ◄─── Defaults (committed)
	  ├─ appsettings.Development.json  ◄─── Dev overrides
	  ├─ Program.cs
	  ├─ DATA_CONFIGURATION.md  ◄─── You are here
	  └─ ... other files
```

---

## Security Checklist

- [ ] User secrets initialized (`dotnet user-secrets init`)
- [ ] Connection string set in user secrets (not in code)
- [ ] `.gitignore` includes `secrets.json` and `.env`
- [ ] No passwords in `appsettings.json` (or masked)
- [ ] Render environment variable set (Render Dashboard)
- [ ] Internal Database URL used for Render production
- [ ] External Database URL used for local development
- [ ] Database user has minimal required permissions
- [ ] SSL/TLS enabled for all database connections
- [ ] No connection strings in logs or error messages

# Testing Your Render PostgreSQL Configuration

This guide helps you verify that your connection configuration is working correctly.

## Pre-Flight Checklist

Before testing, ensure:
- [ ] You have a Render PostgreSQL instance created
- [ ] You have the External Database URL (for local testing)
- [ ] You have the Internal Database URL (for Render production)
- [ ] You've set the connection string in user secrets (local)
- [ ] You've set the environment variable on Render (production)

---

## Test 1: Verify User Secrets Setup (Local)

```bash
cd E-Shop

# Check if user secrets are initialized
dotnet user-secrets list

# You should see:
# ConnectionStrings:DefaultConnection = postgresql://user:password@host:port/database
```

If you see an error about secrets not initialized:
```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "postgresql://user:password@host:port/database"
```

---

## Test 2: Verify Connection String Conversion

The application automatically converts Render's PostgreSQL URL format to Npgsql format.

**Input (Render URL)**:
```
postgresql://admin:MyP@ssw0rd!@postgres-123.render-postgres.com:5432/eshop_db
```

**Converted Output (Npgsql)**:
```
Server=postgres-123.render-postgres.com;Port=5432;Database=eshop_db;User Id=admin;Password=MyP@ssw0rd!;SSL Mode=Require;Trust Server Certificate=true
```

This conversion happens automatically in `ConnectionStringConverter.cs` - **you don't need to do anything**.

---

## Test 3: Local Application Startup

```bash
cd E-Shop
dotnet run
```

### Success Indicators

✅ **Connection Successful**:
- Application starts without connection errors
- Console shows: "Now listening on: http://localhost:XXXX"
- No "refused connection" or "authentication failed" errors
- Logs show successful database migrations

✅ **Database Seeding**:
- Admin role created (or already exists)
- Customer role created (or already exists)
- Admin user created with email from configuration (or already exists)
- No "Could not create Admin role" errors

### Common Test Failure Messages & Solutions

| Error Message | Cause | Solution |
|---|---|---|
| `"No connection could be made because the target machine actively refused it"` | Database URL is wrong or Render DB is offline | Check Render Dashboard - is DB running? Verify URL in user secrets |
| `"failed to authenticate user"` | Wrong username/password | Verify credentials in Render Dashboard → Credentials |
| `"database does not exist"` | Database name is wrong | Check database name in URL matches Render dashboard |
| `"Connection string is not configured"` | User secrets not set | Run: `dotnet user-secrets set ...` |

---

## Test 4: Verify Admin User Creation

After successful startup, test the authentication system:

1. Go to: `http://localhost:5000/Account/Login` (or your app's login page)
2. Try logging in with admin credentials from `appsettings.json`:
   - **Email**: `admin@eshop.local` (default, or as configured)
   - **Password**: `Admin@123456` (default, or as configured)
3. ✅ You should successfully log in

If login fails:
- Check application logs for seeding errors
- Verify admin credentials are set in `appsettings.json` or secrets
- Confirm database migrations completed successfully

---

## Test 5: Database Access Verification

### Using psql Command Line (Optional)

If you have PostgreSQL installed locally:

```bash
# Connect to Render database directly
psql -h <host> -U <user> -d <database> -p 5432 -W

# When prompted, enter password from your connection string
```

Inside psql:
```sql
-- View created tables
\dt

-- Check if AspNetRoles table exists
\d "AspNetRoles"

-- Check if Admin role was created
SELECT * FROM "AspNetRoles";

-- Check if AspNetUsers table exists
SELECT * FROM "AspNetUsers";
```

### Using SQL Query Viewer in Visual Studio (Optional)

If you have SQL Server tools in Visual Studio:
1. View → SQL Server Object Explorer
2. Add Connection
3. Enter Render PostgreSQL details
4. Browse tables and verify data

---

## Test 6: Render Production Deployment

After deploying to Render:

1. Check Render logs (Render Dashboard → Web Service → Logs)
2. Look for:
   - ✅ "Database connection successful"
   - ✅ "Migrations applied"
   - ✅ "Admin user seeded"
   - ❌ No authentication errors

3. Test the production URL:
   - Navigate to your Render app URL
   - Try logging in with admin credentials
   - Verify all features work (without errors)

---

## Test 7: Configuration Hierarchy Test

This test verifies that configuration is being read in the correct priority order.

### Setup Multiple Values

1. Set value in `appsettings.json` (default)
2. Create user secrets with different value (overrides step 1)
3. The user secrets value should win

### Verify

```bash
# Check what value is actually being used
dotnet run
# Watch console output for which connection string is used
```

**Expected Behavior**: User secrets value is used, not the appsettings.json value

---

## Test 8: Connection String Formats

Test that all formats are handled correctly:

### Format 1: Render PostgreSQL URL (Local)
```
postgresql://user:password@host:5432/database
```
✅ Should convert and work

### Format 2: Render PostgreSQL URL (Internal)
```
postgresql://user:password@internal-host:5432/database
```
✅ Should convert and work

### Format 3: Npgsql Format (Already converted)
```
Server=host;Database=database;User Id=user;Password=password
```
✅ Should use as-is (no double-conversion)

### Format 4: Missing Port (Defaults to 5432)
```
postgresql://user:password@host/database
```
✅ Should use port 5432 by default

---

## Test 9: Error Recovery

### Test Scenario: Database Temporarily Down

1. Stop Render database (or disconnect network)
2. Try to run application
3. Expected: Clear error message about connection
4. Restart database
5. Expected: Application connects successfully

### Test Scenario: Invalid Credentials

1. Set user secrets with wrong password
2. Try to run application
3. Expected: "Authentication failed" error
4. Update user secrets with correct password
5. Expected: Application connects successfully

---

## Troubleshooting Matrix

| Symptom | Likely Cause | Verification | Fix |
|---|---|---|---|
| Instant crash on startup | No connection string | `dotnet user-secrets list` | Set connection string in secrets |
| "Connection refused" | Wrong host/port | Verify Render dashboard URL | Update secrets |
| "Authentication failed" | Wrong username/password | Verify Render credentials | Update secrets |
| Slow startup | Network/SSL issue | Check network connectivity | Verify firewall/SSL settings |
| Admin not created | Seeding failed silently | Check application logs | Check database permissions |
| Login fails | Admin not in database | Query AspNetUsers table | Check seeding completed |

---

## Success Checklist

After completing all tests, verify:

- [ ] User secrets are set with Render External URL
- [ ] Application starts without connection errors
- [ ] Database migrations complete successfully
- [ ] Admin user is created in database
- [ ] Admin role and Customer role exist
- [ ] Can log in with admin credentials
- [ ] No SSL/TLS errors
- [ ] Configuration hierarchy works (secrets override appsettings)
- [ ] Connection string conversion works for all formats
- [ ] Production environment variable is set on Render
- [ ] Render deployment connects successfully

---

## Need Help?

If you encounter issues:

1. **Check Render Dashboard**:
   - Is the PostgreSQL instance running? (Green status)
   - Can you view credentials?
   - Are connection limits exceeded?

2. **Review Logs**:
   - Local: Console output from `dotnet run`
   - Render: Logs tab in Render Dashboard

3. **Verify Configuration**:
   - `dotnet user-secrets list` (local)
   - Render Dashboard → Environment Variables (production)

4. **Test Connection Manually**:
   - Use psql if available: `psql -h <host> -U <user> -d <database>`
   - Or check with: `dotnet user-secrets list`

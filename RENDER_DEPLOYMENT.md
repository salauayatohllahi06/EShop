# EShop Render Deployment Guide

Complete instructions for deploying the EShop application to Render using PostgreSQL and Docker.

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Create PostgreSQL Database on Render](#create-postgresql-database-on-render)
3. [Connect GitHub Repository](#connect-github-repository)
4. [Deploy Web Service](#deploy-web-service)
5. [Configure Environment Variables](#configure-environment-variables)
6. [Monitor Deployment](#monitor-deployment)
7. [Migrate Existing Data](#migrate-existing-data)
8. [Test the Application](#test-the-application)
9. [Troubleshooting](#troubleshooting)
10. [Production Checklist](#production-checklist)

## Prerequisites

Before starting, ensure you have:
- A Render account (https://render.com)
- GitHub account with the EShop repository
- PostgreSQL database ready (we'll create this on Render)
- Cloudinary account credentials (optional, if using product images)
- Paystack account credentials (optional, if using Paystack payments)
- Local backup of existing SQL Server data (if applicable)

## Create PostgreSQL Database on Render

### Step 1: Create New PostgreSQL Database

1. Log in to Render dashboard (https://dashboard.render.com)
2. Click **New** → **PostgreSQL**
3. Configure the database:
   - **Name**: `eshop-db` (or your preferred name)
   - **Database**: `eshop_db` (note this name, you'll need it)
   - **User**: `eshop_user` (or your preferred username)
   - **Region**: Choose closest to your users
   - **PostgreSQL Version**: 15 (or latest)
   - **Encryption**: Enable
4. Click **Create Database**
5. Wait for database to initialize (usually 1-2 minutes)
6. Copy the connection string from the database details page

The connection string looks like:
```
postgresql://eshop_user:your_password@dpg-xxxxxx-a.oregon-postgres.render.com:5432/eshop_db
```

### Step 2: Verify Database Connection

Test the connection locally before deploying:

```bash
# Install postgres client if not already installed
# macOS: brew install postgresql
# Ubuntu/Debian: sudo apt-get install postgresql-client
# Windows: Download PostgreSQL installer and add to PATH

# Test connection
psql "postgresql://eshop_user:your_password@dpg-xxxxxx-a.oregon-postgres.render.com:5432/eshop_db"

# If successful, you should see the postgres prompt
# Type \q to exit
```

## Connect GitHub Repository

### Step 1: Push Code to GitHub

Ensure your EShop repository is pushed to GitHub with all changes:

```bash
cd /path/to/E-Shop-backup
git add .
git commit -m "Prepare EShop for Render deployment: PostgreSQL, Docker, environment variables"
git push origin main
```

**Important**: Do NOT commit any `.env` files or secrets to GitHub.

### Step 2: Connect Render to GitHub

1. In Render dashboard, click **New** → **Web Service**
2. Under "Connect a repository", click **Connect your GitHub account**
3. Authorize Render to access your GitHub repositories
4. Search for and select your EShop repository
5. Configure the service:
   - **Name**: `eshop` (or your preferred name)
   - **Environment**: `Docker`
   - **Region**: Same as your database (important for performance)
   - **Branch**: `main` (or your default branch)
   - **Auto-deploy**: Enable (recommended)

## Deploy Web Service

### Step 1: Configure Docker Settings

In the Web Service configuration:

1. **Dockerfile Path**: Leave as `/Dockerfile` (default)
2. **Build Command**: Leave empty (Render will auto-detect)
3. **Start Command**: Leave empty (uses ENTRYPOINT in Dockerfile)

### Step 2: Create the Service

1. Click **Create Web Service**
2. Render will begin the initial build
3. This takes 5-15 minutes depending on dependencies

Watch the build log for any errors. Once build completes, you'll see:
```
Deployment live at https://eshop-xxxxx.onrender.com
```

### Step 3: Verify Initial Deployment

The deployment will likely fail on first attempt due to missing environment variables. This is expected. Continue to the next section.

## Configure Environment Variables

### Step 1: Set Database Connection

1. In Render Web Service dashboard, go to **Environment**
2. Add variable:
   - **Key**: `ConnectionStrings__DefaultConnection`
   - **Value**: Paste your PostgreSQL connection string from Step 1
   - Click **Save**

### Step 2: Set Required Configuration

Add the following environment variables in Render dashboard:

| Variable | Value | Notes |
|----------|-------|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` | Required |
| `Admin__Email` | `your-admin@example.com` | Required; used for admin account |
| `Admin__Password` | `YourSecure123!Password` | Required; min 8 chars with uppercase, lowercase, number, special char |
| `Cloudinary__CloudName` | Your Cloudinary cloud name | Required if using product images |
| `Cloudinary__ApiKey` | Your Cloudinary API key | Required if using product images |
| `Cloudinary__ApiSecret` | Your Cloudinary API secret | Required if using product images; keep private |
| `Paystack__SecretKey` | `sk_live_your_live_key` or `sk_test_your_test_key` | Required if using Paystack; use test key initially |

**Important Security Notes**:
- These variables are encrypted at rest in Render
- Never put secrets in your code or Git repository
- If you accidentally commit a secret, rotate it immediately
- Use Paystack TEST keys first (`sk_test_...`) for testing
- Switch to LIVE keys (`sk_live_...`) only after thorough testing

### Step 3: Save Configuration

After adding all variables, the application will automatically restart with the new configuration.

## Monitor Deployment

### View Logs

1. In Render Web Service dashboard, click **Logs**
2. Watch for startup messages:
   - Database migrations running
   - Admin seeding
   - Application listening on port

Expected successful startup log:
```
info: EShop.Data.IdentitySeeder[0]
	  Admin user already exists or created successfully.
info: Microsoft.Hosting.Lifetime[14]
	  Now listening on: http://0.0.0.0:5000
```

### Check Health

1. Visit your deployment URL: `https://eshop-xxxxx.onrender.com`
2. You should see the EShop homepage

If you see errors:
- Check application logs for details
- Verify all environment variables are set
- See [Troubleshooting](#troubleshooting) section

## Migrate Existing Data

If you have existing data in SQL Server that you want to migrate to PostgreSQL:

### Option A: SQL Server Database Backup Available

1. Create a database dump from SQL Server:
   ```sql
   -- In SQL Server Management Studio
   -- Right-click database → Tasks → Export Data
   -- Export to CSV files or use SQL Server Export Wizard
   ```

2. Use the data migration script:
   ```bash
   cd E-Shop
   dotnet run -- --migrate-data /path/to/backup
   ```
   (Note: Data migration tool not yet implemented; see Option B)

### Option B: Manual Data Migration

If you have local SQL Server data, you can:

1. **For Categories and Products**:
   ```sql
   -- Export from SQL Server
   SELECT * FROM Categories
   SELECT * FROM Products

   -- Convert to INSERT statements for PostgreSQL
   -- Run against Render PostgreSQL database
   ```

2. **For ASP.NET Identity Users**:
   - Export AspNetUsers, AspNetRoles, AspNetUserRoles
   - Preserve password hashes (they're algorithm-agnostic)
   - Run INSERT statements in PostgreSQL

3. **For Orders and OrderItems**:
   - Export Orders and OrderItems
   - Preserve order numbers and payment references
   - Run INSERT statements in PostgreSQL

**Important**: The admin account created by EShop (from Admin__Email and Admin__Password) will be the initial admin user. If migrating existing admin accounts, adjust credentials accordingly.

### Option C: Start Fresh with PostgreSQL

If migrating data is too complex:
1. Use only Render PostgreSQL database (empty)
2. Admin account will be created automatically from Admin__Email and Admin__Password
3. Add categories and products through the admin panel
4. Existing customer accounts won't be available unless migrated

## Test the Application

### Test 1: Homepage and Product Catalog

1. Visit `https://eshop-xxxxx.onrender.com`
2. Verify:
   - Homepage loads with orange Tailwind theme
   - Products display correctly
   - Images load from Cloudinary (if configured)
   - No console errors

### Test 2: User Registration and Login

1. Click **Register** in navigation
2. Create a test account with:
   - Email: `testuser@example.com`
   - Password: `TestPassword123!`
3. Verify email confirmation (if implemented)
4. Log in with test account credentials
5. Verify user session persists

### Test 3: Product Purchase Flow

1. Add products to cart
2. Proceed to checkout
3. If using Paystack:
   - Verify payment page loads
   - Verify HTTPS callback URL works
   - Complete test payment (if using Paystack TEST key)

### Test 4: Admin Panel

1. Log in with Admin credentials (Admin__Email and Admin__Password)
2. Access admin dashboard
3. Verify you can:
   - Add/edit/delete categories
   - Add/edit/delete products
   - Upload images to Cloudinary
   - View orders

### Test 5: Database Persistence

1. Add products/categories through admin panel
2. Restart the application
3. Verify data persists (not lost on restart)

## Troubleshooting

### Application Won't Start

**Error**: "Connection string 'DefaultConnection' is not configured"
- **Solution**: Verify `ConnectionStrings__DefaultConnection` environment variable is set in Render dashboard

**Error**: "Admin seeding failed: Admin__Email is required"
- **Solution**: Add `Admin__Email` environment variable in Render dashboard

**Error**: "Admin seeding failed: Admin__Password is required"
- **Solution**: Add `Admin__Password` environment variable in Render dashboard

### Database Connection Issues

**Error**: "FATAL: Ident authentication failed for user"
- **Solution**: Verify PostgreSQL connection string is correct (check for special characters)

**Error**: "Database does not exist"
- **Solution**: Verify database name in connection string matches Render database name

**Error**: "Host is unreachable"
- **Solution**: 
  - Verify Render database is fully initialized
  - Check firewall/network settings
  - Try connection test locally first

### Cloudinary Images Not Loading

**Problem**: Product images show as broken
- **Solution**:
  - Verify `Cloudinary__CloudName` and `Cloudinary__ApiKey` environment variables
  - Check that image URLs in database are valid Cloudinary URLs
  - Verify Cloudinary account is active

### Paystack Payments Failing

**Error**: "Invalid secret key"
- **Solution**: Verify `Paystack__SecretKey` matches your Paystack account

**Error**: "Callback URL mismatch"
- **Solution**: 
  - Render domain has changed from development localhost
  - Callback URL should be `https://eshop-xxxxx.onrender.com/order/verify-payment`
  - Update in Paystack dashboard

**Error**: "Payment already verified"
- **Solution**: This is normal if payment was verified multiple times; Paystack prevents duplicate verifications

### Application Performance Issues

**Problem**: Slow page loads
- **Solutions**:
  - Check if database region matches Web Service region
  - Monitor Render dashboard for resource usage
  - Consider upgrading to paid tier if needed

**Problem**: Application restarting frequently
- **Solution**:
  - Check application logs for unhandled exceptions
  - Verify all required environment variables are set
  - Check for Out of Memory errors (may need larger instance)

## Production Checklist

Before considering the application production-ready:

### Security
- [ ] All secrets are in environment variables, NOT in code
- [ ] `Admin__Password` is strong (12+ chars, mixed case, numbers, special chars)
- [ ] GitHub repository has no `.env` files committed
- [ ] Paystack is using LIVE keys (`sk_live_...`), not test keys
- [ ] HTTPS is enforced (Render provides automatic HTTPS)
- [ ] No debug information is logged in production logs

### Database
- [ ] PostgreSQL database is created and accessible
- [ ] All environment variables are set in Render
- [ ] Database backups are configured (if critical data)
- [ ] Database migrations have run successfully
- [ ] Admin account was created successfully

### Functionality
- [ ] Homepage loads correctly
- [ ] Product catalog displays correctly
- [ ] Product images load from Cloudinary
- [ ] User registration works
- [ ] User login/logout works
- [ ] Shopping cart works
- [ ] Checkout process works
- [ ] Paystack payments work (if using)
- [ ] Admin panel works
- [ ] Admin can add/edit/delete products

### Monitoring
- [ ] Application logs are accessible
- [ ] Error tracking is configured (optional)
- [ ] Monitoring/alerting is set up for downtime
- [ ] Database health is monitored
- [ ] Disk space is monitored

### Documentation
- [ ] This deployment guide is accessible to team
- [ ] Environment variable documentation is available
- [ ] Runbooks for common issues are documented
- [ ] Backup procedures are documented

## Support and Further Reading

- [Render Documentation](https://render.com/docs)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Security](https://learn.microsoft.com/en-us/aspnet/core/security/)

## Next Steps

1. Create PostgreSQL database on Render (Step 1-2 above)
2. Push code to GitHub
3. Create Web Service on Render pointing to GitHub
4. Configure all environment variables
5. Monitor initial deployment
6. Test all functionality
7. Migrate existing data (if applicable)
8. Enable automatic backups
9. Configure monitoring and alerting
10. Document any custom configurations

**Expected Timeline**: 1-2 hours for initial setup, plus testing time.

---

For questions or issues not covered in this guide, please review the [ENVIRONMENT_VARIABLES.md](./ENVIRONMENT_VARIABLES.md) file or check application logs on Render dashboard.

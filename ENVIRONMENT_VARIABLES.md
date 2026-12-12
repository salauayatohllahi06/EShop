# EShop Environment Variables Configuration

This document explains all environment variables required for EShop deployment.

## Database Configuration

### ConnectionStrings__DefaultConnection
**Required**: Yes  
**Format**: PostgreSQL connection string  
**Example**: `postgresql://user:password@localhost:5432/eshop_db`  
**Render Example**: `postgresql://eshop_user:your_password@dpg-xxxxxx-a.oregon-postgres.render.com:5432/eshop_db`

Npgsql connection string for PostgreSQL database. Must be set before application startup. The application will throw an InvalidOperationException if not configured.

## ASP.NET Core Configuration

### ASPNETCORE_ENVIRONMENT
**Required**: Yes  
**Default**: `Development`  
**Production Value**: `Production`

Controls whether the application runs in development or production mode. Set to `Production` on Render for security.

### ASPNETCORE_URLS
**Required**: No (optional)  
**Default**: `http://0.0.0.0:5000`  
**Render Note**: Render automatically sets the PORT environment variable; configure ASPNETCORE_URLS to `http://0.0.0.0:${PORT}` or just use the default.

## Cloudinary Configuration

### Cloudinary__CloudName
**Required**: Yes (if using product images)  
**Type**: String  
**Example**: `your-cloud-name`

Your Cloudinary cloud name. Used to construct image URLs and authorize uploads.

### Cloudinary__ApiKey
**Required**: Yes (if using product images)  
**Type**: String  
**Example**: `123456789012345`

Your Cloudinary API key (not the API secret). Used for server-side image operations.

### Cloudinary__ApiSecret
**Required**: Yes (if using product images)  
**Type**: String  
**Example**: `your_cloudinary_api_secret`

Your Cloudinary API secret. **NEVER commit to GitHub.** Use Render's environment variable settings.

## Paystack Payment Configuration

### Paystack__SecretKey
**Required**: Yes (if using Paystack payments)  
**Type**: String  
**Example**: `sk_live_your_live_secret_key` or `sk_test_your_test_secret_key`

Your Paystack secret key. 
- **Test Environment**: Use `sk_test_...` key from Paystack dashboard
- **Production**: Use `sk_live_...` key from Paystack dashboard

**NEVER commit to GitHub or expose to frontend.** Use Render's environment variable settings.

### Paystack__CallbackUrl
**Optional**: Usually auto-generated from request  
**Format**: HTTPS URL  
**Example**: `https://your-render-domain.onrender.com/order/verify-payment`

If hardcoding callback URL, use your Render domain with HTTPS.

## Admin Account Seeding

### Admin__Email
**Required**: Yes  
**Type**: String  
**Example**: `admin@example.com`

Email address for the admin user created on first application startup. If not configured, the application will throw an InvalidOperationException.

### Admin__Password
**Required**: Yes  
**Type**: String  
**Security Note**: Use a strong password (min 8 chars, uppercase, lowercase, digit, special char)

Password for the admin user created on first application startup. If not configured, the application will throw an InvalidOperationException.

## Render-Specific Configuration

### PORT
**Set by**: Render automatically  
**Default**: `5000`  
**Usage**: The Docker container listens on `0.0.0.0:${PORT}`

Render automatically sets the PORT environment variable. The application ASPNETCORE_URLS should include this port.

## Environment Variable Setup Instructions

### For Local Development
Create a `.env.local` file in the project root (do NOT commit to Git):
```
ConnectionStrings__DefaultConnection=postgresql://localhost/eshop_dev
ASPNETCORE_ENVIRONMENT=Development
Cloudinary__CloudName=your-cloud-name
Cloudinary__ApiKey=your-api-key
Cloudinary__ApiSecret=your-api-secret
Paystack__SecretKey=sk_test_your_test_key
Admin__Email=admin@localhost.local
Admin__Password=DevelopmentPassword123!
```

Load this file using dotnet user-secrets or through launch settings.

### For Render Deployment

1. Create a PostgreSQL database on Render
2. In Render Web Service settings:
   - Go to **Environment** section
   - Add each variable manually using Render's UI
   - Variables are encrypted at rest

**Critical Variables for Render** (must be set):
```
ConnectionStrings__DefaultConnection=postgresql://...
ASPNETCORE_ENVIRONMENT=Production
Cloudinary__CloudName=...
Cloudinary__ApiKey=...
Cloudinary__ApiSecret=...
Paystack__SecretKey=sk_live_...
Admin__Email=...
Admin__Password=...
```

## Security Best Practices

1. **Never commit secrets to GitHub**
   - Use `.gitignore` for `.env*` files
   - Use Render's built-in environment variable settings
   - Use dotnet user-secrets for local development

2. **Use strong passwords**
   - Admin password should be 12+ characters
   - Include uppercase, lowercase, numbers, special characters

3. **Different keys for different environments**
   - Use Paystack TEST keys (`sk_test_...`) in development
   - Use Paystack LIVE keys (`sk_live_...`) only in production
   - Use separate Cloudinary accounts if possible

4. **Rotate secrets regularly**
   - If a secret is exposed, rotate it immediately
   - Update in both Render and all dependent systems

## Validation Checklist

Before deploying to Render, verify:
- [ ] All required variables are set in Render's environment settings
- [ ] `ConnectionStrings__DefaultConnection` connects to your Render PostgreSQL database
- [ ] `Admin__Email` and `Admin__Password` are set
- [ ] Cloudinary variables match your Cloudinary account
- [ ] Paystack__SecretKey uses correct environment (test vs. live)
- [ ] No secrets are committed to GitHub
- [ ] Application logs confirm successful startup and database migration

## Troubleshooting

### "Connection string 'DefaultConnection' is not configured"
- Render: Add `ConnectionStrings__DefaultConnection` to environment variables
- Local: Add to `.env.local` or launch settings

### "Admin seeding failed: Admin__Email is required"
- Render: Add `Admin__Email` to environment variables
- Local: Add to `.env.local`

### "Admin seeding failed: Admin__Password is required"
- Render: Add `Admin__Password` to environment variables
- Local: Add to `.env.local`

### Cloudinary images not loading
- Verify `Cloudinary__CloudName` and `Cloudinary__ApiKey` match your Cloudinary account
- Check that existing image URLs in products table are valid Cloudinary URLs

### Paystack payments not working
- Verify `Paystack__SecretKey` is correct (test vs. live)
- Ensure callback URL in Paystack dashboard matches Render domain
- Check application logs for Paystack API errors

## See Also
- [RENDER_DEPLOYMENT.md](./RENDER_DEPLOYMENT.md) - Complete Render deployment guide
- [Database Migration Guide](./DATABASE_MIGRATION.md) - Migrating existing SQL Server data

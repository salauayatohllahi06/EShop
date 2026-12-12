# EShop Project Audit Report
**Date:** 2026-12-12  
**Status:** Ready for Production Migration to Render with PostgreSQL

---

## 1. PROJECT OVERVIEW

**Project Name:** EShop  
**Framework:** ASP.NET Core (net10.0)  
**Current Database:** SQL Server Express (LocalDB)  
**Target Database:** PostgreSQL  
**Target Deployment:** Render  
**Root Namespace:** E_Shop  

---

## 2. CURRENT ARCHITECTURE ANALYSIS

### 2.1 Database & ORM
- **Current:** SQL Server Express with EF Core 10.0.0
- **Status:** ✅ SQL Server provider is installed
- **Issue:** PostgreSQL provider (Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0) is already in csproj
- **Action:** Remove SQL Server dependency, configure PostgreSQL as default

### 2.2 Database Context
- **File:** `ApplicationDbContext.cs`
- **Inheritance:** `IdentityDbContext<IdentityUser>`
- **DbSets:** Products, Categories, Orders, OrderItems
- **Unique Constraints:** 
  - `Order.OrderNumber` (Unique Index)
  - `Order.PaymentReference` (Unique Index with SQL Server filter `[PaymentReference] IS NOT NULL`)
- **Precision Columns:** 
  - `Order.TotalAmount` (18, 2)
  - `OrderItem.UnitPrice` (18, 2)
  - `OrderItem.Subtotal` (18, 2)
- **Foreign Keys:** Configured with cascade/restrict behavior
- **Status:** ✅ Models are clean and standard

### 2.3 Models & Relationships
1. **Product**
   - ID, Name, Description, Price (decimal), ImageUrl, CategoryId (FK), Stock
   - Linked to Category (1:Many)

2. **Category**
   - ID, Name, Description, ImageUrl
   - Linked to Products (1:Many)

3. **Order**
   - ID, OrderNumber (unique), UserId (FK to Identity), CustomerName, Email, PhoneNumber
   - DeliveryAddress, City, OrderDate, Status
   - PaymentMethod, PaymentStatus, PaymentReference (unique), PaidAt
   - TotalAmount (decimal), Items (1:Many to OrderItems)

4. **OrderItem**
   - ID, OrderId (FK), ProductId (FK), ProductName, ProductImageUrl
   - UnitPrice (decimal), Quantity, Subtotal (decimal)

5. **ASP.NET Core Identity**
   - IdentityUser, IdentityRole, UserRoles, Claims, Logins, Tokens
   - Status: ✅ Properly configured with custom store via IdentityDbContext

### 2.4 Authentication & Authorization
- **Framework:** ASP.NET Core Identity
- **Roles:** Admin, Customer
- **Admin Seeder:** Located in `IdentitySeeder.cs`
  - Runs on application startup
  - Reads credentials from configuration: `Admin:Email` and `Admin:Password`
  - Throws `InvalidOperationException` if configuration is missing
- **Status:** ✅ Works but requires environment variable configuration for Render

### 2.5 EF Core Migrations
- **Count:** 8 migrations
- **Status:** ✅ SQL Server migrations exist
- **Action Required:** Create new PostgreSQL migrations after switching provider
- **Existing Migrations:**
  1. 20261204025443_EShop (Initial)
  2. 20261204173022_Categories
  3. 20261205113150_AddCategoriesTable
  4. 20261205140000_RequireProductCategory
  5. 20261205144034_AddCategoryImageUrl
  6. 20261205144133_AddCategoryImage
  7. 20261205203647_AddOrdersAndOrderItems
  8. 20261205212509_AddAdminIdentity
  9. 20261206132910_AddCustomerUserIdToOrders

### 2.6 External Integrations
1. **Cloudinary (Image Hosting)**
   - **Service:** `CloudinaryService.cs`
   - **Configuration:** `Cloudinary:CloudName`, `Cloudinary:ApiKey`, `Cloudinary:ApiSecret`
   - **Usage:** Product images stored in Cloudinary (not local filesystem)
   - **Status:** ✅ Environment variable support exists
   - **Issue:** Currently reads from `appsettings.json` (empty keys)

2. **Paystack (Payment Processing)**
   - **Configuration:** `Paystack:SecretKey`, `Paystack:CallbackUrl`
   - **CallbackUrl:** Currently hardcoded to `https://localhost:7000/Order/PaystackCallback`
   - **Status:** ⚠️ Callback URL needs to be configurable for Render domain
   - **Endpoint:** `Order/PaystackCallback` exists in OrderController

3. **WhatsApp (Optional)**
   - **Configuration:** `WhatsApp:PhoneNumber`
   - **Status:** ✅ Configured but not critical

### 2.7 Frontend & Styling
- **CSS Framework:** Tailwind CSS 3.4.19
- **Input File:** `wwwroot/css/site.css`
- **Output File:** `wwwroot/css/output.css`
- **Config:** `tailwind.config.js` properly set up for `.cshtml` views
- **Status:** ⚠️ Build target in .csproj runs with `--watch` (development mode)
- **Issue:** Production Docker build will fail without CSS generation
- **Package:** Autoprefixer and PostCSS installed

### 2.8 Views & Layout
- **Master Layout:** `Views/Shared/_Layout.cshtml`
- **Branding:** "Psycho Store" with orange theme (`text-orange-600`)
- **CSS References:** 
  - Bootstrap CDK
  - Custom `site.css`
  - `tailwind.styles.css`
  - `output.css` (Tailwind output)
  - Font Awesome 6.7.2
- **Status:** ✅ Orange theme is preserved; no changes needed to UI

### 2.9 Controllers
- **AccountController** - User login/register
- **AdminController** - Admin dashboard
- **CartController** - Shopping cart management
- **CategoryController** - Category management
- **CustomerAccountController** - Customer profile
- **CustomerController** - Customer operations
- **HomeController** - Home page
- **OrderController** - Order processing, Paystack integration
- **ProductController** - Product management
- **Status:** ✅ All controllers are standard ASP.NET Core MVC

### 2.10 Services
- **CloudinaryService** - Image upload/management
- **Status:** ✅ Single service, well-structured

### 2.11 Program.cs Configuration
- **Status:** ⚠️ Several issues for production:
  1. Database configuration hardcoded to SQL Server
  2. Session timeout set to 2 hours (fine for production)
  3. Identity validation rules well-configured (8+ chars, mixed case, digits, symbols)
  4. Cloudinary configuration reads from IConfiguration (✅ good)
  5. No HTTPS redirect middleware for behind-proxy scenarios
  6. No ForwardedHeaders middleware for Render proxy

### 2.12 Dependencies (NuGet Packages)
```
Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.0)
Microsoft.EntityFrameworkCore (10.0.0)
Microsoft.EntityFrameworkCore.Design (10.0.0)
Microsoft.EntityFrameworkCore.SqlServer (10.0.0) ⚠️ TO REMOVE
Microsoft.EntityFrameworkCore.Tools (10.0.0)
Npgsql.EntityFrameworkCore.PostgreSQL (10.0.0) ✅ READY
CloudinaryDotNet (1.29.3)
System.Security.Cryptography.Pkcs (9.0.21)
System.Security.Cryptography.ProtectedData (9.0.5)
```

---

## 3. DEPLOYMENT READINESS ASSESSMENT

### ✅ STRENGTHS
1. Modern .NET 10 framework
2. Proper Identity implementation with seeding
3. Cloudinary integration (no local file dependency)
4. Well-structured models and relationships
5. PostgreSQL provider already in dependencies
6. No complex business logic preventing migration
7. Orange theme will be preserved

### ⚠️ ISSUES TO ADDRESS

| # | Category | Issue | Severity | Action |
|---|----------|-------|----------|--------|
| 1 | Database | SQL Server connection string in appsettings.json | HIGH | Remove SQL Server references, switch to PostgreSQL |
| 2 | Database | Tailwind CSS build runs with --watch in production | HIGH | Update csproj build target for production |
| 3 | Program.cs | No ForwardedHeaders middleware for Render proxy | HIGH | Add ForwardedHeaders configuration |
| 4 | Program.cs | HTTPS redirection always enabled | MEDIUM | Make HTTPS redirect conditional for proxy scenarios |
| 5 | Paystack | Callback URL hardcoded in appsettings.json | MEDIUM | Make configurable via environment variable |
| 6 | Cloudinary | Config keys empty in appsettings.json | MEDIUM | Environment variable support exists (OK) |
| 7 | Admin Seeder | No error logging for startup failures | MEDIUM | Will catch on deployment |
| 8 | Migrations | SQL Server-specific migration syntax | HIGH | Create new PostgreSQL migrations |
| 9 | Dockerfile | Does not exist | CRITICAL | Create production-ready Dockerfile |
| 10 | .dockerignore | Does not exist | MEDIUM | Create to exclude unnecessary files |

---

## 4. DATABASE SCHEMA COMPATIBILITY

### SQL Server → PostgreSQL Considerations
1. **Unique Index with Filter:**
   ```sql
   -- SQL Server
   CREATE UNIQUE INDEX idx_payment_reference 
   ON [Order] ([PaymentReference]) 
   WHERE [PaymentReference] IS NOT NULL;

   -- PostgreSQL (EF Core will generate correct syntax)
   CREATE UNIQUE INDEX idx_payment_reference 
   ON "Order" ("PaymentReference") 
   WHERE "PaymentReference" IS NOT NULL;
   ```
   **Status:** ✅ EF Core handles this correctly

2. **Precision/Scale Columns (18,2):**
   - SQL Server: `NUMERIC(18,2)`
   - PostgreSQL: `NUMERIC(18,2)` (identical syntax)
   - **Status:** ✅ No changes needed

3. **Identity Columns:**
   - SQL Server: `IDENTITY(1,1)`
   - PostgreSQL: `SERIAL` or `IDENTITY` (10.13+)
   - **Status:** ✅ EF Core generates correct syntax

4. **String Types:**
   - `nvarchar()` → `character varying()`
   - `nvarchar(max)` → `text`
   - **Status:** ✅ EF Core handles transparently

5. **DateTime Handling:**
   - SQL Server: `DATETIME2`
   - PostgreSQL: `timestamp without time zone`
   - **Status:** ✅ No changes needed

---

## 5. DATA MIGRATION STRATEGY

### Current State
- Existing SQL Server database may contain:
  - Categories
  - Products
  - Orders & OrderItems
  - ASP.NET Identity Users, Roles, Claims
  - User-Role Mappings

### Migration Approach (3 Options)

**Option A: Manual Export → Import (Recommended if small dataset)**
1. Export each table from SQL Server as CSV
2. Import into PostgreSQL using `COPY` command
3. Preserve all IDs, relationships

**Option B: EF Core Database Copy**
1. Use DbContext to read from SQL Server
2. Write to PostgreSQL in same transaction
3. Requires custom C# utility

**Option C: SQL Migration Scripts**
1. Generate SQL Server export
2. Convert to PostgreSQL syntax
3. Run against PostgreSQL

---

## 6. RENDER-SPECIFIC REQUIREMENTS

### Environment Variables Needed
```
DATABASE_URL=postgresql://user:password@host:port/dbname
ConnectionStrings__DefaultConnection=postgresql://...
Cloudinary__CloudName=...
Cloudinary__ApiKey=...
Cloudinary__ApiSecret=...
Admin__Email=admin@psychostore.com
Admin__Password=SecureP@ssw0rd!
Paystack__SecretKey=sk_live_...
Paystack__CallbackUrl=https://yourdomain.render.com/Order/PaystackCallback
ASPNETCORE_ENVIRONMENT=Production
```

### Docker Requirements
- Port must listen on `0.0.0.0:${PORT}` (Render injected)
- .NET 10 SDK for build
- .NET 10 ASP.NET Runtime for execution
- Node.js for Tailwind build
- PostgreSQL client not needed (connection via connection string)

---

## 7. REMAINING MANUAL ACTIONS

1. ✅ Inspect entire solution (COMPLETED)
2. ⏳ Remove SQL Server package
3. ⏳ Update Program.cs for PostgreSQL
4. ⏳ Add ForwardedHeaders middleware
5. ⏳ Create PostgreSQL migrations
6. ⏳ Fix Tailwind build in production
7. ⏳ Create Dockerfile
8. ⏳ Create .dockerignore
9. ⏳ Create environment variable documentation
10. ⏳ Set up data migration utility
11. ⏳ Create RENDER_DEPLOYMENT.md
12. ⏳ Test locally with PostgreSQL

---

## 8. NEXT STEPS

**Phase 1: Database Migration**
- Remove SQL Server provider
- Update Program.cs to use PostgreSQL
- Create new EF Core migrations
- Create data migration utility

**Phase 2: Docker & Deployment**
- Create Dockerfile
- Create .dockerignore
- Fix Tailwind production build
- Create deployment documentation

**Phase 3: Security & Configuration**
- Ensure all secrets use environment variables
- Add ForwardedHeaders middleware
- Validate Paystack callback URL handling
- Test complete authentication flow

**Phase 4: Testing & Validation**
- Build entire solution
- Validate Tailwind CSS generation
- Test with PostgreSQL locally
- Create deployment checklist

---

## RECOMMENDATION

**Proceed to Phase 1** after approval. All issues are solvable with standard ASP.NET Core and PostgreSQL best practices. No architectural rewrites needed.

**Estimated Effort:**
- Database Migration: 1-2 hours
- Docker Configuration: 1 hour
- Tailwind Fix: 30 minutes
- Testing & Validation: 1-2 hours
- **Total: ~4-5.5 hours**

---

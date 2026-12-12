# EShop SQL Server to PostgreSQL Data Migration Guide

Complete guide for migrating existing data from SQL Server Express to PostgreSQL.

## Table of Contents
1. [Before You Start](#before-you-start)
2. [Data Export from SQL Server](#data-export-from-sql-server)
3. [Data Import to PostgreSQL](#data-import-to-postgresql)
4. [Manual Data Migration](#manual-data-migration)
5. [Verification](#verification)
6. [Troubleshooting](#troubleshooting)

## Before You Start

### Prerequisites
- Access to SQL Server database with existing data
- PostgreSQL client tools installed
- Backup of SQL Server database (before exporting)
- PostgreSQL database already created on Render (see RENDER_DEPLOYMENT.md)

### Important Considerations
- Existing customer passwords will be preserved (they're algorithm-agnostic hashes)
- Existing order numbers, payment references, and IDs will be preserved
- Existing product images stored in Cloudinary will work (no changes needed)
- If you're not migrating data, skip this guide and use Render's empty PostgreSQL

## Data Export from SQL Server

### Step 1: Backup SQL Server Database

Before exporting any data, create a backup:

1. Open SQL Server Management Studio (SSMS)
2. Right-click your EShop database → **Tasks** → **Back Up...**
3. Configure:
   - **Backup type**: Full
   - **Backup to**: File (location of your choice)
   - **File name**: `EShop_Backup_$(DATE).bak`
4. Click **OK** and wait for backup to complete
5. Save the `.bak` file in a safe location

### Step 2: Export Categories Table

Export categories from SQL Server to CSV:

1. In SSMS, right-click database → **Tasks** → **Export Data...**
2. Configure data source:
   - **Data Source**: SQL Server Native Client (your database)
   - **Server name**: (Local) or your SQL Server instance
   - **Database**: EShop
3. Configure destination:
   - **Destination**: Flat File Destination
   - **File path**: `C:\Exports\Categories.csv`
4. Configure mapping:
   - **Source**: Categories
   - **Destination**: Categories.csv
5. Configure column mapping:
   - Ensure all columns are mapped
   - Important columns: `Id`, `Name`, `Description`
6. Click **Finish** and wait for export
7. Verify `Categories.csv` is created

### Step 3: Export Products Table

Export products from SQL Server to CSV:

1. Repeat Step 2, but:
   - **Source table**: Products
   - **File path**: `C:\Exports\Products.csv`
   - **Important columns**: `Id`, `Name`, `Description`, `Price`, `Stock`, `CategoryId`, `ImageUrl`
2. Wait for export to complete
3. Verify `Products.csv` is created

### Step 4: Export Orders Table

Export orders from SQL Server to CSV:

1. Repeat Step 2, but:
   - **Source table**: Orders
   - **File path**: `C:\Exports\Orders.csv`
   - **Important columns**: `Id`, `UserId`, `OrderDate`, `TotalAmount`, `Status`, `ShippingAddress`, `PaymentReference`
2. Wait for export to complete
3. Verify `Orders.csv` is created

### Step 5: Export OrderItems Table

Export order items from SQL Server to CSV:

1. Repeat Step 2, but:
   - **Source table**: OrderItems
   - **File path**: `C:\Exports\OrderItems.csv`
   - **Important columns**: `Id`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `Subtotal`
2. Wait for export to complete
3. Verify `OrderItems.csv` is created

### Step 6: Export ASP.NET Identity Tables

ASP.NET Identity is more complex. For each table, repeat the export process:

#### AspNetUsers
1. Source table: `AspNetUsers`
2. File path: `C:\Exports\AspNetUsers.csv`
3. Important columns: `Id`, `UserName`, `Email`, `PasswordHash`, `PhoneNumber`, `EmailConfirmed`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`

#### AspNetRoles
1. Source table: `AspNetRoles`
2. File path: `C:\Exports\AspNetRoles.csv`
3. Important columns: `Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`

#### AspNetUserRoles
1. Source table: `AspNetUserRoles`
2. File path: `C:\Exports\AspNetUserRoles.csv`
3. Important columns: `UserId`, `RoleId`

### Step 7: Verify Exports

Check that all CSV files are created and have data:

```powershell
# PowerShell command to check exports
Get-ChildItem C:\Exports\*.csv -File | ForEach-Object {
	Write-Host "File: $($_.Name) - Size: $($_.Length) bytes"
}
```

Expected output:
```
File: Categories.csv - Size: XXXX bytes
File: Products.csv - Size: XXXX bytes
File: Orders.csv - Size: XXXX bytes
File: OrderItems.csv - Size: XXXX bytes
File: AspNetUsers.csv - Size: XXXX bytes
File: AspNetRoles.csv - Size: XXXX bytes
File: AspNetUserRoles.csv - Size: XXXX bytes
```

## Data Import to PostgreSQL

### Step 1: Prepare PostgreSQL Database

1. Connect to Render PostgreSQL database:
```bash
psql "postgresql://eshop_user:password@dpg-xxxxx.onrender.com:5432/eshop_db"
```

2. Run migrations to create schema:
```bash
cd E-Shop
dotnet ef database update
```

This creates all tables but leaves them empty.

### Step 2: Import Categories

Convert CSV to PostgreSQL INSERT statements:

```sql
-- Connect to PostgreSQL
psql "postgresql://eshop_user:password@dpg-xxxxx.onrender.com:5432/eshop_db"

-- Import from CSV (adjust path for your system)
\COPY "Categories" ("Id", "Name", "Description", "ConcurrencyStamp") 
FROM 'C:\Exports\Categories.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Verify import
SELECT COUNT(*) as category_count FROM "Categories";
-- Should show your original category count
```

### Step 3: Import Products

Similar to categories:

```sql
-- Import products
\COPY "Products" ("Id", "Name", "Description", "Price", "Stock", "CategoryId", "ImageUrl", "ConcurrencyStamp") 
FROM 'C:\Exports\Products.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Verify import
SELECT COUNT(*) as product_count FROM "Products";
-- Should show your original product count
```

### Step 4: Import Orders

```sql
-- Import orders
\COPY "Orders" ("Id", "UserId", "OrderDate", "TotalAmount", "Status", "ShippingAddress", "PaymentReference", "ConcurrencyStamp") 
FROM 'C:\Exports\Orders.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Verify import
SELECT COUNT(*) as order_count FROM "Orders";
-- Should show your original order count
```

### Step 5: Import OrderItems

```sql
-- Import order items
\COPY "OrderItems" ("Id", "OrderId", "ProductId", "Quantity", "UnitPrice", "Subtotal", "ConcurrencyStamp") 
FROM 'C:\Exports\OrderItems.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Verify import
SELECT COUNT(*) as orderitem_count FROM "OrderItems";
-- Should show your original order item count
```

### Step 6: Import ASP.NET Identity Tables

```sql
-- Import users
\COPY "AspNetUsers" ("Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "PasswordHash", "PhoneNumber", "EmailConfirmed", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") 
FROM 'C:\Exports\AspNetUsers.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Import roles
\COPY "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp") 
FROM 'C:\Exports\AspNetRoles.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');

-- Import user roles
\COPY "AspNetUserRoles" ("UserId", "RoleId") 
FROM 'C:\Exports\AspNetUserRoles.csv' 
WITH (FORMAT csv, HEADER true, DELIMITER ',', NULL 'NULL');
```

### Step 7: Reset Identity Sequences

After importing data, PostgreSQL needs to reset auto-increment sequences:

```sql
-- Reset sequences to prevent ID conflicts
SELECT setval(pg_get_serial_sequence('"Categories"', 'Id'), COALESCE(MAX("Id"), 0) + 1) FROM "Categories";
SELECT setval(pg_get_serial_sequence('"Products"', 'Id'), COALESCE(MAX("Id"), 0) + 1) FROM "Products";
SELECT setval(pg_get_serial_sequence('"Orders"', 'Id'), COALESCE(MAX("Id"), 0) + 1) FROM "Orders";
SELECT setval(pg_get_serial_sequence('"OrderItems"', 'Id'), COALESCE(MAX("Id"), 0) + 1) FROM "OrderItems";
```

## Manual Data Migration

If CSV export is not feasible, you can manually migrate data:

### Option 1: SQL Script Export from SQL Server

Export SQL Server data as SQL INSERT statements:

```sql
-- In SQL Server Management Studio
-- Generate INSERT statements for Categories
SELECT 'INSERT INTO "Categories" ("Id", "Name", "Description") VALUES (' 
  + CAST(Id AS VARCHAR) + ', ''' + REPLACE(Name, '''', '''''') + ''', ''' + REPLACE(ISNULL(Description, ''), '''', '''''') + ''');'
FROM Categories
ORDER BY Id;
```

Copy the output and run in PostgreSQL.

### Option 2: Use pgAdmin Interface

1. Download and install pgAdmin (PostgreSQL GUI)
2. Connect to Render PostgreSQL database
3. Use pgAdmin's data import tools to import CSV files
4. Verify data in each table

### Option 3: Create C# Migration Utility (Advanced)

If you have complex data transformation needs, create a .NET utility:

```csharp
// Program.cs in a migration utility
using Microsoft.EntityFrameworkCore;
using EShop.Data;
using System;

var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
builder.UseNpgsql("postgresql://eshop_user:password@localhost:5432/eshop_db");

using (var context = new ApplicationDbContext(builder.Options))
{
	// Connect to SQL Server for reading
	var sqlServerContext = new ApplicationDbContext(
		new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlServer("Server=.;Database=EShop;Integrated Security=true;")
			.Options
	);

	// Copy categories
	var categories = sqlServerContext.Categories.ToList();
	context.Categories.AddRange(categories);

	// Copy products
	var products = sqlServerContext.Products.ToList();
	context.Products.AddRange(products);

	// Copy ASP.NET Identity users
	var users = sqlServerContext.Users.ToList();
	context.Users.AddRange(users);

	// Save all changes
	context.SaveChanges();
	Console.WriteLine("Migration completed successfully!");
}
```

## Verification

### Verify Category Import

```sql
-- Connect to PostgreSQL and verify
SELECT COUNT(*) as total_categories FROM "Categories";
SELECT * FROM "Categories" LIMIT 5;
```

Expected: Same number of categories as your SQL Server database, with correct names and descriptions.

### Verify Product Import

```sql
SELECT COUNT(*) as total_products FROM "Products";
SELECT "Id", "Name", "Price", "CategoryId" FROM "Products" LIMIT 5;

-- Verify category foreign key relationships
SELECT p."Id", p."Name", c."Name" as "CategoryName"
FROM "Products" p
LEFT JOIN "Categories" c ON p."CategoryId" = c."Id"
LIMIT 10;
```

Expected: Products linked to correct categories, all prices preserved.

### Verify Order Import

```sql
SELECT COUNT(*) as total_orders FROM "Orders";
SELECT "Id", "UserId", "OrderDate", "TotalAmount", "Status" FROM "Orders" LIMIT 5;
```

Expected: All orders with correct dates and amounts.

### Verify User Import

```sql
SELECT COUNT(*) as total_users FROM "AspNetUsers";
SELECT "Id", "UserName", "Email" FROM "AspNetUsers" LIMIT 5;

-- Verify user roles are linked
SELECT u."UserName", r."Name" as "RoleName"
FROM "AspNetUsers" u
LEFT JOIN "AspNetUserRoles" ur ON u."Id" = ur."UserId"
LEFT JOIN "AspNetRoles" r ON ur."RoleId" = r."Id"
LIMIT 10;
```

Expected: All users imported, roles correctly assigned.

### Full Data Integrity Check

```sql
-- Check for orphaned references
SELECT COUNT(*) as orphaned_products 
FROM "Products" p
WHERE NOT EXISTS (SELECT 1 FROM "Categories" c WHERE c."Id" = p."CategoryId");

SELECT COUNT(*) as orphaned_orderitems 
FROM "OrderItems" oi
WHERE NOT EXISTS (SELECT 1 FROM "Orders" o WHERE o."Id" = oi."OrderId");

-- If counts are 0, data integrity is preserved
```

## Troubleshooting

### "COPY failed: missing data for column"

**Cause**: CSV header doesn't match table columns
**Solution**:
- Verify CSV column headers exactly match table column names
- Use PostgreSQL column names (quoted with double quotes)
- Check for extra/missing columns

### "Duplicate key value violates unique constraint"

**Cause**: Trying to import IDs that already exist
**Solution**:
- Ensure database is empty before importing (or truncate tables)
- Delete admin user created by seeding before importing existing users
- Reset sequences properly

### "Password hashes not working after import"

**Cause**: Password hash format incompatibility
**Solution**:
- ASP.NET Core Identity uses algorithm-agnostic hashes
- If passwords don't work after import, users must reset password
- Password hashes should be preserved exactly as exported

### "Foreign key constraint violation"

**Cause**: Importing related data in wrong order
**Solution**:
- Always import in this order: Categories → Products → Roles → Users → UserRoles → Orders → OrderItems
- Ensure parent records exist before importing child records
- Check for NULL foreign keys that should reference valid records

### "Sequence already exists / permission denied"

**Cause**: Import attempted on non-empty database
**Solution**:
- Backup existing data
- Truncate all tables: `TRUNCATE TABLE "OrderItems", "Orders", "Products", "Categories", "AspNetUserRoles", "AspNetRoles", "AspNetUsers" CASCADE;`
- Re-run imports

### "Connection refused / host unreachable"

**Cause**: PostgreSQL server not accessible
**Solution**:
- Verify Render database is fully initialized
- Test connection with psql command first
- Check firewall/network restrictions
- Verify connection string is correct

## Post-Migration Steps

1. **Test the application**:
   - Deploy to Render (see RENDER_DEPLOYMENT.md)
   - Verify existing users can log in
   - Verify existing products display correctly
   - Verify existing orders are visible

2. **Reset user passwords** (if needed):
   - If any users can't log in, use "Forgot Password" feature
   - Or have admin reset their password from admin panel

3. **Verify payment references**:
   - Check that existing orders have PaymentReference values
   - Verify Paystack integration works with existing payment references

4. **Test image URLs**:
   - Verify existing product images load from Cloudinary
   - If images don't appear, check Cloudinary credentials in environment variables

5. **Archive exports** (cleanup):
   - After successful migration, zip and backup your export CSV files
   - Delete local CSV exports (they may contain sensitive data)
   - Keep the SQL Server backup (.bak file) in a safe location

---

**Important**: After migration, thoroughly test all functionality before making the application public.

For questions or issues, refer to [RENDER_DEPLOYMENT.md](./RENDER_DEPLOYMENT.md) or PostgreSQL documentation.

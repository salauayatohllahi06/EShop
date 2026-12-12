using System;

namespace EShop.Data
{
    /// <summary>
    /// Converts Render PostgreSQL connection URLs to Npgsql connection strings.
    /// Render provides URLs in format: postgresql://user:password@host:port/database
    /// Npgsql expects: Server=host;Port=port;Database=database;User Id=user;Password=password
    /// </summary>
    public static class ConnectionStringConverter
    {
        /// <summary>
        /// Converts a Render PostgreSQL URL to an Npgsql connection string.
        /// </summary>
        /// <param name="connectionString">Connection string (URL or standard format)</param>
        /// <returns>Npgsql-compatible connection string</returns>
        public static string ConvertToNpgsqlFormat(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

            // If it doesn't start with postgresql://, assume it's already in Npgsql format
            if (!connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
                return connectionString;

            try
            {
                var uri = new Uri(connectionString);

                var host = uri.Host;
                var port = uri.Port == -1 ? 5432 : uri.Port;
                var database = uri.AbsolutePath.TrimStart('/');
                var userInfo = uri.UserInfo.Split(':');
                var userId = userInfo[0];
                var password = userInfo.Length > 1 ? userInfo[1] : string.Empty;

                // Build Npgsql connection string
                return $"Server={host};Port={port};Database={database};User Id={userId};Password={password};SSL Mode=Require;Trust Server Certificate=true";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to convert connection string from Render PostgreSQL URL format. " +
                    $"Expected format: postgresql://user:password@host:port/database. " +
                    $"Error: {ex.Message}", ex);
            }
        }
    }
}

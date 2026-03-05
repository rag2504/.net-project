# SQL Server Connection String Examples

## Common Connection String Formats

### 1. Windows Authentication (Recommended for Development)
```json
"Server=localhost;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 2. SQL Server Express (LocalDB)
```json
"Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 3. SQL Server with Username/Password
```json
"Server=localhost;Database=MOM_Database;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

### 4. Named Instance
```json
"Server=localhost\\INSTANCENAME;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 5. Remote SQL Server
```json
"Server=192.168.1.100;Database=MOM_Database;User Id=username;Password=password;TrustServerCertificate=True;"
```

### 6. SQL Server with Port
```json
"Server=localhost,1433;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 7. Azure SQL Database
```json
"Server=tcp:yourserver.database.windows.net,1433;Database=MOM_Database;User Id=username@yourserver;Password=password;Encrypt=True;TrustServerCertificate=False;"
```

## How to Update Connection String

### Location
File: `WebApplication1/appsettings.json`

### Format
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING_HERE"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## Testing Your Connection

### Method 1: SQL Server Management Studio (SSMS)
1. Open SSMS
2. Use the same server name from your connection string
3. If you can connect in SSMS, the connection string should work

### Method 2: Command Line
```bash
sqlcmd -S localhost -d MOM_Database -E
```

For SQL Express:
```bash
sqlcmd -S localhost\SQLEXPRESS -d MOM_Database -E
```

With username/password:
```bash
sqlcmd -S localhost -d MOM_Database -U sa -P YourPassword
```

## Common Issues and Solutions

### Issue: "Cannot open database"
**Solution**: Database doesn't exist. Run `SQL_Setup.sql` first.

### Issue: "Login failed for user"
**Solutions**:
- Check username/password
- Use Windows Authentication (Trusted_Connection=True)
- Enable SQL Server Authentication in SQL Server

### Issue: "A network-related error occurred"
**Solutions**:
- Check SQL Server service is running
- Verify server name is correct
- Check firewall settings
- Enable TCP/IP in SQL Server Configuration Manager

### Issue: "Certificate chain was issued by an authority that is not trusted"
**Solution**: Add `TrustServerCertificate=True` to connection string

## Finding Your SQL Server Instance Name

### Method 1: SQL Server Configuration Manager
1. Open SQL Server Configuration Manager
2. Look at "SQL Server Services"
3. Instance name is shown (e.g., MSSQLSERVER, SQLEXPRESS)

### Method 2: Command Line
```bash
sqlcmd -L
```
This lists all SQL Server instances on your network.

### Method 3: Registry
```bash
reg query "HKLM\SOFTWARE\Microsoft\Microsoft SQL Server" /s | findstr "InstalledInstances"
```

## Connection String Components Explained

### Server
- `localhost` - Local machine
- `127.0.0.1` - Local machine (IP)
- `.` - Local machine (shorthand)
- `(local)` - Local machine
- `localhost\SQLEXPRESS` - Named instance

### Database
- Name of your database (MOM_Database)

### Authentication
- `Trusted_Connection=True` - Windows Authentication
- `User Id=username;Password=password` - SQL Authentication

### Security
- `TrustServerCertificate=True` - Trust self-signed certificates
- `Encrypt=True` - Encrypt connection (Azure)

### Timeout
- `Connection Timeout=30` - Connection timeout in seconds
- `Command Timeout=30` - Command timeout in seconds

## Example: Complete appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## Quick Test

After updating your connection string, test it:

1. Run the application
2. Try to login
3. If login page appears → Connection works!
4. If error page → Check connection string

## Need Help?

1. Check SQL Server is running:
   - Open Services (services.msc)
   - Look for "SQL Server (MSSQLSERVER)" or "SQL Server (SQLEXPRESS)"
   - Status should be "Running"

2. Test in SSMS first:
   - If SSMS can't connect, fix that first
   - Then use the same connection details in appsettings.json

3. Enable TCP/IP:
   - SQL Server Configuration Manager
   - SQL Server Network Configuration
   - Protocols for [Instance]
   - Enable TCP/IP
   - Restart SQL Server service

## Default Connection String (Included)

The project comes with this default:
```json
"Server=localhost;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

This works for:
- SQL Server (default instance)
- Windows Authentication
- Local development

If this doesn't work, try SQL Express version:
```json
"Server=localhost\\SQLEXPRESS;Database=MOM_Database;Trusted_Connection=True;TrustServerCertificate=True;"
```

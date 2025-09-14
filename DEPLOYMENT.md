# Deployment Guide

## Prerequisites

### Development Environment
- Visual Studio 2019 or later
- .NET Framework 4.7.2 or later
- SQL Server 2016 or later (LocalDB acceptable for development)

### Production Environment
- Windows Server 2016 or later
- .NET Framework 4.7.2 Runtime
- SQL Server 2016 or later
- IIS (for web deployment if applicable)

## Database Setup

### 1. Create Database
```sql
CREATE DATABASE pharmacy;
```

### 2. Create Tables
```sql
-- Users table
CREATE TABLE users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    userRole NVARCHAR(50) NOT NULL,
    userName NVARCHAR(100) NOT NULL UNIQUE,
    pass NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

-- Medicine table
CREATE TABLE medicine (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID NVARCHAR(50) NOT NULL UNIQUE,
    MedicineName NVARCHAR(100) NOT NULL,
    MedicineNumber NVARCHAR(50) NOT NULL,
    ManufactureDate DATETIME NOT NULL,
    ExpirationDate DATETIME NOT NULL,
    Quantity INT NOT NULL,
    PricePerUnit DECIMAL(10,2) NOT NULL,
    AddedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

-- Purchases table
CREATE TABLE Purchases (
    PurchaseID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID NVARCHAR(50) NOT NULL,
    MedicineName NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    PricePerUnit DECIMAL(10,2) NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    DateOfBuy DATETIME DEFAULT GETDATE(),
    IsBought BIT DEFAULT 0,
    UserId INT NULL
);
```

### 3. Insert Default Admin User
```sql
INSERT INTO users (userRole, userName, pass) 
VALUES ('Administrator', 'Mostafa', 'Mostafa');
```

## Configuration

### 1. Update Connection String
Edit `App.config`:
```xml
<connectionStrings>
    <add name="PharmacyDB" 
         connectionString="data source=YOUR_SERVER;database=pharmacy;integrated security=True" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 2. Environment-Specific Settings
For different environments, update the following in `App.config`:
```xml
<appSettings>
    <add key="ApplicationName" value="Pharmacy Management System" />
    <add key="ApplicationVersion" value="2.0.0" />
    <add key="DefaultAdminUsername" value="Mostafa" />
    <add key="DefaultAdminPassword" value="Mostafa" />
</appSettings>
```

## Build and Deploy

### 1. Build Configuration
```bash
# Debug build
dotnet build "Pharmacy Management Sysytem.csproj" --configuration Debug

# Release build
dotnet build "Pharmacy Management Sysytem.csproj" --configuration Release
```

### 2. Deployment Steps
1. Build the application in Release mode
2. Copy the contents of `bin/Release/` to target server
3. Ensure SQL Server is accessible from target machine
4. Update connection string for production database
5. Test database connectivity
6. Run the application

### 3. File Structure After Deployment
```
Deployment Folder/
├── Pharmacy Management Sysytem.exe
├── Pharmacy Management Sysytem.exe.config
├── Guna.UI2.dll
├── System.Data.SqlClient.dll
└── [Other dependencies]
```

## Security Considerations

### 1. Database Security
- Use Windows Authentication for SQL Server
- Create dedicated service account with minimal privileges
- Enable SQL Server encryption
- Regular security updates

### 2. Application Security
- Store sensitive configuration in secure locations
- Implement proper error handling to avoid information disclosure
- Regular security audits
- Keep .NET Framework updated

### 3. Network Security
- Use encrypted connections to database
- Implement firewall rules
- Regular network security assessments

## Monitoring and Maintenance

### 1. Logging
- Application logs in Windows Event Viewer
- Database connection monitoring
- Performance monitoring

### 2. Backup Strategy
- Regular database backups
- Application configuration backups
- Disaster recovery procedures

### 3. Updates
- Regular .NET Framework updates
- SQL Server updates
- Application patches

## Troubleshooting

### Common Issues

#### Database Connection Issues
- Verify SQL Server is running
- Check connection string
- Ensure Windows Authentication is enabled
- Verify firewall settings

#### Application Startup Issues
- Check .NET Framework version
- Verify all dependencies are present
- Check Windows Event Viewer for errors

#### Performance Issues
- Monitor database performance
- Check for long-running queries
- Optimize database indexes
- Monitor memory usage

### Error Codes
- **DB001**: Database connection failed
- **AUTH001**: Authentication failed
- **VAL001**: Validation error
- **SYS001**: System error

## Performance Optimization

### 1. Database Optimization
- Create appropriate indexes
- Optimize query performance
- Regular database maintenance

### 2. Application Optimization
- Monitor memory usage
- Optimize data access patterns
- Implement caching where appropriate

### 3. Network Optimization
- Use connection pooling
- Optimize data transfer
- Implement compression where beneficial

## Scaling Considerations

### 1. Horizontal Scaling
- Load balancing for multiple instances
- Database clustering
- Distributed caching

### 2. Vertical Scaling
- Increase server resources
- Optimize application performance
- Database performance tuning

## Compliance and Standards

### 1. Data Protection
- GDPR compliance considerations
- Data encryption at rest and in transit
- Regular security audits

### 2. Industry Standards
- Healthcare data protection standards
- Software development best practices
- Regular code reviews

This deployment guide ensures a smooth and secure deployment of the Pharmacy Management System in any environment.

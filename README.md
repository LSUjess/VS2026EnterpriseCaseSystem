# VS2026 Enterprise Case System

An enterprise-grade case management system built with ASP.NET Core, designed to handle case tracking, assignment, notes, attachments, and comprehensive audit trails.

## Features

- **Case Management**: Create, update, assign, and track cases with priority levels
- **Role-Based Access Control**: Admin, Manager, and Agent roles with granular permissions
- **Case Notes**: Add internal and external notes to cases
- **File Attachments**: Upload and manage case-related documents
- **Audit Trail**: Comprehensive audit logging for all case activities
- **Background Jobs**: Automated email notifications using Hangfire
- **Logging**: Structured logging with Serilog (Console, File, and SQL Server sinks)
- **User Management**: Built on ASP.NET Core Identity
- **Dashboard**: Real-time monitoring with Hangfire Dashboard (Admin only)

## Technologies

- **Framework**: ASP.NET Core 8.0
- **Database**: SQL Server / SQL Server LocalDB
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Background Jobs**: Hangfire
- **Logging**: Serilog
- **UI**: Razor Pages / MVC

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended) or Visual Studio Code
- SQL Server 2019+ or SQL Server LocalDB (included with Visual Studio)
- Git

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/VS2026EnterpriseCaseSystem.git
cd VS2026EnterpriseCaseSystem
```

### 2. Database Setup

The application is configured to use SQL Server LocalDB by default. The database will be created automatically on first run.

#### Option A: Automatic (Recommended)
Simply run the application - migrations will be applied automatically.

#### Option B: Manual Migration
```bash
cd VS2026EnterpriseCaseSystem
dotnet ef database update
```

Or using Package Manager Console in Visual Studio:
```powershell
Add-Migration InitialCreate
Update-Database
```

### 3. Configuration

Update `appsettings.json` if you need to change the database connection:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EnterpriseCaseSystem;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 4. Run the Application

**Visual Studio:**
- Press `F5` or `Ctrl+F5`

**Command Line:**
```bash
cd VS2026EnterpriseCaseSystem
dotnet run
```

The application will be available at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

### 5. Default Users

After the first run, the following users will be seeded:

| Role    | Email              | Password      |
|---------|--------------------|---------------|
| Admin   | admin@example.com  | Admin@123     |
| Manager | manager@example.com| Manager@123   |
| Agent   | agent@example.com  | Agent@123     |

> **Note**: Change these passwords immediately in production!

## Project Structure

```
VS2026EnterpriseCaseSystem/
├── Controllers/         # MVC Controllers
├── Data/               # DbContext and database configurations
├── Jobs/               # Hangfire background jobs
├── Migrations/         # Entity Framework migrations
├── Models/             # Domain models and entities
├── Pages/              # Razor Pages
├── Services/           # Business logic and services
├── wwwroot/            # Static files (CSS, JS, images)
├── appsettings.json    # Application configuration
└── Program.cs          # Application entry point
```

## Key Components

### Models
- **ApplicationUser**: Extended Identity user with FirstName and LastName
- **Case**: Main case entity with status, priority, and assignments
- **CaseNote**: Notes attached to cases (internal/external)
- **CaseAttachment**: File attachments for cases
- **CaseAudit**: Audit trail for case activities

### Services
- **ICaseService**: Case CRUD operations
- **ICaseNoteService**: Note management
- **IAuditService**: Audit logging
- **IFileService**: File upload/download handling
- **IEmailService**: Email notifications

### Background Jobs
- **EmailNotificationJob**: Sends automated email notifications for case updates

## Authorization Policies

- **AdminOnly**: Requires Admin role
- **ManagerOrAdmin**: Requires Admin or Manager role
- **AgentOrHigher**: Requires Admin, Manager, or Agent role

## Hangfire Dashboard

Access the Hangfire dashboard (Admin only) at:
```
https://localhost:7001/hangfire
```

Monitor background jobs, recurring tasks, and job execution history.

## Logging

Logs are written to:
- **Console**: Real-time log output
- **File**: `logs/log-YYYYMMDD.txt` (30-day retention)
- **SQL Server**: `Logs` table in the database

## Development

### Adding a Migration

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Building the Project

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

## Deployment

### Prerequisites
- SQL Server database
- IIS or Azure App Service
- .NET 8.0 Runtime

### Steps
1. Update `appsettings.json` with production connection strings
2. Change default user passwords in `SeedData.cs`
3. Set environment to Production
4. Publish the application:
   ```bash
   dotnet publish -c Release -o ./publish
   ```
5. Deploy to your hosting environment

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server LocalDB is running: `sqllocaldb start mssqllocaldb`
- Check connection string in `appsettings.json`
- Verify database exists: `sqllocaldb info mssqllocaldb`

### Migration Issues
- Delete `Migrations` folder and recreate:
  ```bash
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

### Hangfire Issues
- Check that SQL Server connection is working
- Verify Hangfire tables exist in database
- Check Hangfire dashboard for job failures

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

For issues, questions, or contributions, please open an issue on GitHub.

## Acknowledgments

- ASP.NET Core Team
- Entity Framework Core Team
- Hangfire
- Serilog

---

**Note**: This is an enterprise application. Ensure proper security measures, including:
- Strong password policies
- HTTPS enforcement
- Regular security updates
- Proper access control
- Data encryption at rest and in transit

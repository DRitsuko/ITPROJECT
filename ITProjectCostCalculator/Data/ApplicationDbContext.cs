using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<ProjectResource> ProjectResources { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Contractor> Contractors { get; set; } = null!;
    public DbSet<Equipment> Equipment { get; set; } = null!;
    public DbSet<Document> Documents { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Workspace> Workspaces { get; set; } = null!;
    public DbSet<WorkspaceUser> WorkspaceUsers { get; set; } = null!;

    public Workspace EnsureDefaultWorkspace()
    {
        EnsureSqliteSchema();

        var workspace = Workspaces.FirstOrDefault();
        if (workspace != null) return workspace;

        workspace = new Workspace
        {
            CompanyName = "Default Company",
            Subdomain = "default",
            ManagerFullName = "Администратор",
            ManagerPosition = "Руководитель",
            LogoPath = string.Empty,
            ContactPhone = "+7 (000) 000-00-00",
            ContactEmail = "admin@example.com",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        Workspaces.Add(workspace);
        SaveChanges();
        return workspace;
    }

    private void EnsureSqliteSchema()
    {
        if (Database.ProviderName != "Microsoft.EntityFrameworkCore.Sqlite")
            return;

        var connection = Database.GetDbConnection();
        var wasClosed = connection.State == ConnectionState.Closed;
        if (wasClosed) connection.Open();

        try
        {
            EnsureColumn("Workspaces", "Subdomain", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "ManagerPosition", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "LogoPath", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "ContactPhone", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "ContactEmail", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "CreatedAt", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Workspaces", "UpdatedAt", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Users", "Username", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "Email", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "PasswordHash", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "FirstName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "LastName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "MiddleName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "Position", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "WorkspaceId", "INTEGER", connection);
            EnsureColumn("Users", "IsGlobalAdmin", "INTEGER NOT NULL DEFAULT 0", connection);
            EnsureColumn("Users", "IsCommercialDirector", "INTEGER NOT NULL DEFAULT 0", connection);
            EnsureColumn("Users", "IsAccountant", "INTEGER NOT NULL DEFAULT 0", connection);
            EnsureColumn("Users", "IsHR", "INTEGER NOT NULL DEFAULT 0", connection);
            EnsureColumn("Users", "IsActive", "INTEGER NOT NULL DEFAULT 1", connection);
            EnsureColumn("Users", "CreatedAt", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Users", "UpdatedAt", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Customers", "CustomerType", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Customers", "INN", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Customers", "Phone", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Customers", "Address", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Employees", "LastName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Employees", "FirstName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Employees", "MiddleName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Employees", "EmploymentType", "TEXT NOT NULL DEFAULT 'ГПХ'", connection);
            EnsureColumn("Employees", "UnitOfMeasure", "TEXT NOT NULL DEFAULT 'days'", connection);
            EnsureColumn("Employees", "ServiceName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Employees", "MonthlySalary", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Employees", "TaxRate", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Employees", "Notes", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Contractors", "ContractorType", "TEXT NOT NULL DEFAULT 'ИП'", connection);
            EnsureColumn("Contractors", "UnitOfMeasure", "TEXT NOT NULL DEFAULT 'hours'", connection);
            EnsureColumn("Contractors", "ServiceName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Contractors", "TaxRate", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Contractors", "Notes", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Equipment", "AcquisitionType", "TEXT NOT NULL DEFAULT 'Собственное'", connection);
            EnsureColumn("Equipment", "OperatingCost", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Equipment", "UnitOfMeasure", "TEXT NOT NULL DEFAULT 'hours'", connection);
            EnsureColumn("Equipment", "ServiceName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Equipment", "Notes", "TEXT NOT NULL DEFAULT ''", connection);

            EnsureColumn("Projects", "Status", "TEXT NOT NULL DEFAULT 'Планирование'", connection);
            EnsureColumn("Projects", "StartDate", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Projects", "EndDate", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("Projects", "TechnicalSpecification", "TEXT", connection);
            EnsureColumn("Projects", "TaxRate", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Projects", "BaseCost", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Projects", "CostWithMargin", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Projects", "NetProfit", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Projects", "FinalCost", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("Projects", "CustomerId", "INTEGER", connection);

            EnsureColumn("ProjectResources", "ResourceName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("ProjectResources", "ResourceType", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("ProjectResources", "ResourceId", "INTEGER", connection);
            EnsureColumn("ProjectResources", "ServiceName", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("ProjectResources", "StartDate", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("ProjectResources", "EndDate", "TEXT NOT NULL DEFAULT ''", connection);
            EnsureColumn("ProjectResources", "IntervalType", "TEXT NOT NULL DEFAULT 'Hours'", connection);
            EnsureColumn("ProjectResources", "Quantity", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("ProjectResources", "CostPerUnit", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("ProjectResources", "BaseCost", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("ProjectResources", "Margin", "TEXT NOT NULL DEFAULT '0'", connection);
            EnsureColumn("ProjectResources", "TotalCost", "TEXT NOT NULL DEFAULT '0'", connection);
        }
        finally
        {
            if (wasClosed) connection.Close();
        }
    }

    private void EnsureColumn(string tableName, string columnName, string definition, System.Data.Common.DbConnection connection)
    {
        if (TableHasColumn(tableName, columnName, connection))
            return;

        using var command = connection.CreateCommand();
        command.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {definition};";
        command.ExecuteNonQuery();
    }

    private static bool TableHasColumn(string tableName, string columnName, System.Data.Common.DbConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info('{tableName}')";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (reader.GetString(1).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Basic relationships
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Resources)
            .WithOne(r => r.Project)
            .HasForeignKey(r => r.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkspaceUser>()
            .HasOne(wu => wu.Workspace)
            .WithMany(w => w.WorkspaceUsers)
            .HasForeignKey(wu => wu.WorkspaceId);

        modelBuilder.Entity<WorkspaceUser>()
            .HasOne(wu => wu.User)
            .WithMany()
            .HasForeignKey(wu => wu.UserId);
    }
}

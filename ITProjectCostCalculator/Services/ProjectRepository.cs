using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Services
{
    public class ProjectRepository
    {
        private readonly ApplicationDbContext _db;

        public ProjectRepository(ApplicationDbContext db)
        {
            _db = db;
        }

public IEnumerable<Project> GetAll(Models.User? user = null)
    {
        var query = _db.Projects
            .Include(p => p.Resources)
            .Include(p => p.Customer)
            .AsQueryable();

        if (user != null && !user.IsGlobalAdmin && user.WorkspaceId.HasValue)
        {
            query = query.Where(p => p.WorkspaceId == user.WorkspaceId);
        }

        return query.ToList();
    }

    public Project? Get(int id, Models.User? user = null)
    {
        var query = _db.Projects
            .Include(p => p.Resources)
            .Include(p => p.Customer)
            .AsQueryable();

        if (user != null && !user.IsGlobalAdmin && user.WorkspaceId.HasValue)
        {
            query = query.Where(p => p.WorkspaceId == user.WorkspaceId);
        }

        return query.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Project project)
        {
            _db.Projects.Add(project);
            _db.SaveChanges();
        }

        public void Update(Project project)
        {
            _db.Projects.Update(project);
            _db.SaveChanges();
        }

        public Workspace GetOrCreateWorkspace()
        {
            var workspace = _db.Workspaces.FirstOrDefault();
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

            _db.Workspaces.Add(workspace);
            return workspace;
        }
    }
}

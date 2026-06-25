using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ITProjectCostCalculator.Data;
using ITProjectCostCalculator.Models;

namespace ITProjectCostCalculator.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _db;

        public User? CurrentUser { get; private set; }

        public UserService(ApplicationDbContext db)
        {
            _db = db;
        }

        public IEnumerable<User> GetActiveUsers()
        {
            return _db.Users.Include(u => u.Workspace).Where(u => u.IsActive).ToList();
        }

        public void EnsureDefaultAdmin()
        {
            var workspace = _db.EnsureDefaultWorkspace();
            CurrentUser = _db.Users.Include(u => u.Workspace).FirstOrDefault(u => u.IsActive && u.IsGlobalAdmin);
            if (CurrentUser != null) return;

            if (!_db.Users.Any())
            {
                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    FirstName = "Админ",
                    LastName = "Админ",
                    Position = "Администратор",
                    IsActive = true,
                    IsGlobalAdmin = true,
                    Workspace = workspace,
                    WorkspaceId = workspace.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Users.Add(admin);
                _db.SaveChanges();
                CurrentUser = admin;
                return;
            }

            CurrentUser = _db.Users.Include(u => u.Workspace).FirstOrDefault(u => u.IsActive);
        }

        public void SetCurrentUser(User? user)
        {
            if (user == null) return;
            CurrentUser = _db.Users.Include(u => u.Workspace).FirstOrDefault(u => u.Id == user.Id);
        }

        public bool CanManageUsers => CurrentUser != null && (CurrentUser.IsGlobalAdmin || CurrentUser.IsHR);
        public bool CanManageWorkspaces => CurrentUser != null && CurrentUser.IsGlobalAdmin;
        public bool CanEditProjects => CurrentUser != null && CurrentUser.IsActive;
        public bool CanViewAllProjects => CurrentUser != null && CurrentUser.IsGlobalAdmin;
    }
}

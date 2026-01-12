using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Infrastructure.Repository
{
    public class UserRepository(AppContextInMemory context) : IUserRepository
    {
        private readonly AppContextInMemory _context = context ?? throw new ArgumentNullException(nameof(context));

        public Task<User?> GetByIdAsync(Guid id)
        {
            return _context.TryGetUser(id, out var user)
                ? Task.FromResult(user)
                : Task.FromResult<User?>(null);
        }
        public Task<bool> AddProjectAsync(Guid userId, Project project)
        {
            if (!_context.TryGetUser(userId, out var user))
            {
                return Task.FromResult(false);
            }

            if (project.ProjectId == Guid.Empty)
            {
                project.ProjectId = Guid.NewGuid();
            }

            // Create a shallow copy of the user and replace the collection to avoid in-place concurrent mutation.
            var updated = new User
            {
                Id = user!.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                SelectedProjects = user.SelectedProjects is null ? [] : [..user.SelectedProjects],
                SavedSites = user.SavedSites is null ? [] : [..user.SavedSites]
            };

            updated.SelectedProjects.Add(project);

            _context.AddOrUpdateUser(updated);

            return Task.FromResult(true);
        }

        public Task<bool> RemoveSiteAsync(Guid userId, Guid siteId)
        {
            if (!_context.TryGetUser(userId, out var user))
            {
                return Task.FromResult(false);
            }

            var siteExists = user!.SavedSites?.Exists(s => s.SiteId == siteId) ?? false;
            if (!siteExists)
            {
                return Task.FromResult(false);
            }

            var updated = new User
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                SelectedProjects = user.SelectedProjects is null ? [] : [.. user.SelectedProjects],
                SavedSites = user.SavedSites is null ? [] : [.. user.SavedSites.Where(s => s.SiteId != siteId)]
            };

            _context.AddOrUpdateUser(updated);
            return Task.FromResult(true);
        }
        public Task<User> CreateAsync(User user)
        {
            var created = _context.AddOrUpdateUser(user);
            return Task.FromResult(created);
        }
    }
}

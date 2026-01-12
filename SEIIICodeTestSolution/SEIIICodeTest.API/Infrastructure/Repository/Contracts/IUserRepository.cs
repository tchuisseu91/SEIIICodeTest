using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Infrastructure.Repository.Contracts
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<bool> AddProjectAsync(Guid userId, Project project);
        Task<bool> RemoveSiteAsync(Guid userId, Guid siteId);
        Task<User> CreateAsync(User user);
    }
}

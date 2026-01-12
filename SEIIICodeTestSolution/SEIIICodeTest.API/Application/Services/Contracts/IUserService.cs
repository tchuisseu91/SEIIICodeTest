using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Application.Services.Contracts
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<bool> AddProjectAsync(Guid userId, Project project);
        Task<bool> RemoveSiteAsync(Guid userId, Guid siteId);
        Task<User> CreateAsync(User user);
    }
}

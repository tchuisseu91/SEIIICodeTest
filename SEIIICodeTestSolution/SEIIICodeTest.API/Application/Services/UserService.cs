using SEIIICodeTest.API.Application.Services.Contracts;
using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;

namespace SEIIICodeTest.API.Application.Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));

        public Task<User?> GetByIdAsync(Guid id) => _userRepository.GetByIdAsync(id);
        public Task<bool> AddProjectAsync(Guid userId, Project project) => _userRepository.AddProjectAsync(userId, project);
        public Task<bool> RemoveSiteAsync(Guid userId, Guid siteId) => _userRepository.RemoveSiteAsync(userId, siteId);
        public Task<User> CreateAsync(User user) => _userRepository.CreateAsync(user);
    }
}

using Ms_bank_crud.Entities;

namespace Ms_bank_crud.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByUsernameAsync(string username);
        Task<User> CreateAsync(User user);
        Task DeleteAsync(Guid id);
    }
}

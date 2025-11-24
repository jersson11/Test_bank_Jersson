namespace Ms_bank_crud.Services
{
    public interface IPasswordHasher
    {
        void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt);
        bool VerifyPassword(string password, string storedHash, string storedSalt);
    }
}

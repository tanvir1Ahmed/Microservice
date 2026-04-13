using Dapper;
using ECommece.Core.DTO;
using ECommece.Core.RepositoryContracts;
using eCommerce.Core.Entities;
using ECommerce.Infrastructure.DbContext;

namespace ECommerce.Infrastructure.Repositories;

internal class UserRepository : IUserRepository
{
    private readonly DapperDbContext _dbContext;

    public UserRepository(DapperDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserID = Guid.NewGuid();
        string query = "INSERT INTO public.\"Users\" (\"UserID\", \"Email\", \"Password\", \"PersonName\", \"Gender\") VALUES (@UserID, @Email, @Password, @PersonName, @Gender)";
        int rowAffected=await _dbContext.DbConnection.ExecuteAsync(query, user);
        if(rowAffected > 0)
        {
            return user;
        }
        else
        {
            return null;
        }
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
    {
        return new ApplicationUser()
        {
            UserID=Guid.NewGuid(),
            Email=email,
            Password=password,
            PersonName="Test User",
            Gender=GenderOptions.Male.ToString()
        };
    }
}

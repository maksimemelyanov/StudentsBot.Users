namespace StudentsBot.Users.Domain.Users;

public interface IUserRepository
{
    Task<User?> GetById(int id, CancellationToken cancellationToken);
    Task<IEnumerable<User>> GetAll(CancellationToken cancellationToken);
    Task<int> Add(User user, CancellationToken cancellationToken);
    Task Update(User user, CancellationToken cancellationToken);
    Task Delete(int id, CancellationToken cancellationToken);
}
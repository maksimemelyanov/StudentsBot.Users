using StudentsBot.Users.Application.Users;
using User = Students.UsersGrpc.User;

namespace StudentsBot.Users.Mappers;

public static class UserMapper
{
    public static User Map(this UserDto source)
    {
        return new User()
        {
            Id = source.Id,
            Username = source.Username,
            TelegramId = source.TelegramId,
            StudentId = source.StudentId
        };
    }
    
    public static IEnumerable<User> Map(this IEnumerable<UserDto> source)
    {
        return source.Select(g => g.Map());
    }
}
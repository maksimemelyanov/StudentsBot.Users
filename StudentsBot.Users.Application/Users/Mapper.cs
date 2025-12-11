using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users;

public static class Mapper
{
    public static UserDto Map(this User user)
    {
        return new UserDto() { Username = user.Username, TelegramId = user.TelegramId, StudentId = user.StudentId, Id = user.Id};
    }
}
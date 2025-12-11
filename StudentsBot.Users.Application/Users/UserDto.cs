namespace StudentsBot.Users.Application.Users;

public class UserDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public long TelegramId { get; set; }
    public int StudentId { get; set; }
}
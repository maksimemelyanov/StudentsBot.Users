namespace StudentsBot.Users.Domain.Users;

public class User : BaseEntity
{
    public int Id { get; set; }
    public long TelegramId { get; set; }
    public string? Username { get; set; }
    public int StudentId { get; set; }
}
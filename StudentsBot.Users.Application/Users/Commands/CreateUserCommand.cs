using MediatR;
using Students.StudentsGrpc;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users.Commands;

public record CreateUserCommand(long TelegramId, string? Username, int StudentId) : IRequest<int>;

public class CreateUserCommandHandler(IUserRepository userRepository, StudentsGrpService.StudentsGrpServiceClient studentsClient) : IRequestHandler<CreateUserCommand, int>
{
    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var student = await
            studentsClient.GetStudentByIdAsync(new GetStudentByIdRequest() {Id = request.StudentId}, cancellationToken: cancellationToken);
        if (student.Value is null)
            throw new ArgumentException(nameof(request.StudentId));
        var user = new User() { TelegramId = request.TelegramId, Username = request.Username, StudentId = request.StudentId};
        return await userRepository.Add(user, cancellationToken);
    }
}
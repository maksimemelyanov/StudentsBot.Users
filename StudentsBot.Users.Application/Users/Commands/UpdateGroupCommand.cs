using MediatR;
using StudentsBot.Users.Domain.Exceptions;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users.Commands;

public record UpdateUserCommand(int Id, long TelegramId, string? Username) : IRequest;

public class UpdateUserCommandHandler(IUserRepository userRepository) : IRequestHandler<UpdateUserCommand>
{
    public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetById(request.Id, cancellationToken);
        if (user == null)
            throw new EntityNotFoundException();
        user.Username = request.Username;
        user.TelegramId = request.TelegramId;
        await userRepository.Update(user, cancellationToken);
    }
}
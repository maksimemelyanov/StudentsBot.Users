using MediatR;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest;

public class DeleteUserCommandHandler(IUserRepository userRepository) : IRequestHandler<DeleteUserCommand>
{
    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        await userRepository.Delete(request.Id, cancellationToken);
    }
}
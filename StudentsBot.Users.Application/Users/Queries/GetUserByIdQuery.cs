using MediatR;
using StudentsBot.Users.Domain.Exceptions;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserDto>;

public class GetUserByIdQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUserByIdQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetById(request.Id, cancellationToken);
        if (user != null)
            return user.Map();
        throw new EntityNotFoundException();
    }
}
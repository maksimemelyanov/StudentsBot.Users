using MediatR;
using StudentsBot.Users.Domain.Users;

namespace StudentsBot.Users.Application.Users.Queries;

public record GetUsersQuery : IRequest<IEnumerable<UserDto>>;

public class GetUsersQueryHadler(IUserRepository userRepository) : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
{
    public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return (await userRepository.GetAll(cancellationToken)).Select(g => g.Map());
    }
}
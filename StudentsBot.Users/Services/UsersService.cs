using Grpc.Core;
using MediatR;
using Students.UsersGrpc;
using StudentsBot.Users.Application.Users.Commands;
using StudentsBot.Users.Application.Users.Queries;
using StudentsBot.Users.Domain.Exceptions;
using StudentsBot.Users.Mappers;

namespace StudentsBot.Users.Services;

public class UsersService(IMediator mediator) : Students.UsersGrpc.Users.UsersBase
{
    public override async Task<GetUserByIdResponse> GetUserById(GetUserByIdRequest request, ServerCallContext context)
    {
        try
        {
            var user = await mediator.Send(new GetUserByIdQuery(request.Id));
            return new GetUserByIdResponse()
            {
                Value = user.Map()
            };
        }
        catch (EntityNotFoundException e)
        {
            return null;
        }
    }
    
    public override async Task<GetUsersResponse> GetUsers(GetUsersRequest request, ServerCallContext context)
    {
        var users = await mediator.Send(new GetUsersQuery());
        var response = new GetUsersResponse();
        response.Value.Add(users.Map());
        return response;
    }
    
    public override async Task<CreateUserResponse> CreateUser(CreateUserRequest request, ServerCallContext context)
    {
        var userId = await mediator.Send(new CreateUserCommand(request.TelegramId, request.Username, request.StudentId));
        return new CreateUserResponse() { Id = userId };
    }
    
    public override async Task<UpdateUserResponse> UpdateUser(UpdateUserRequest request, ServerCallContext context)
    {
        await mediator.Send(new UpdateUserCommand(request.Id, request.TelegramId, request.Username));
        return new UpdateUserResponse();
    }
    
    public override async Task<DeleteUserResponse> DeleteUser(DeleteUserRequest request, ServerCallContext context)
    {
        await mediator.Send(new DeleteUserCommand(request.Id));
        return new DeleteUserResponse();
    }
}
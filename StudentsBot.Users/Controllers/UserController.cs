using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentsBot.Users.Application.Users;
using StudentsBot.Users.Application.Users.Commands;
using StudentsBot.Users.Application.Users.Queries;
using StudentsBot.Users.Domain.Exceptions;

namespace StudentsBot.Users.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<UserDto?> GetById(int id)
    {
        try
        {
            return await mediator.Send(new GetUserByIdQuery(id));
        }
        catch (EntityNotFoundException e)
        {
            return null;
        }
        
    }

    [HttpGet]
    public async Task<IEnumerable<UserDto>> GetAll()
    {
        return await mediator.Send(new GetUsersQuery());
    }

    [HttpPost]
    public async Task<int> Create(CreateUserCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut]
    public async Task Update(UpdateUserCommand command)
    {
        await mediator.Send(command);
    }
    
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await mediator.Send(new DeleteUserCommand(id));
    }
}
using Microsoft.EntityFrameworkCore;
using Students.StudentsGrpc;
using StudentsBot.Users.Application;
using StudentsBot.Users.Domain.Users;
using StudentsBot.Users.Infrastructure;
using StudentsBot.Users.Infrastructure.Users;
using StudentsBot.Users.Services;

namespace StudentsBot.Users;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("UserDb")));
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddGrpc();
        builder.Services.AddGrpcReflection();
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AssemblyMarker).Assembly));
        builder.Services.AddGrpcClient<StudentsGrpService.StudentsGrpServiceClient>(o => o.Address = new Uri("https://localhost:7087"));
        var app = builder.Build();
        app.MapGrpcService<UsersService>();
        app.MapGrpcReflectionService();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.UseSwagger();
        app.UseSwaggerUI();
        app.Run();
    }
}
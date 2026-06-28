using LiteBus.Commands.Abstractions;

namespace CleanArchitectureIdentityDemo.Application.Users.RegisterUser
{
    public record RegisterUserCommand(
        string Email,
        string Password) : ICommand<RegisterUserResponse>;
}

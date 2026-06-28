using LiteBus.Commands.Abstractions;

namespace CleanArchitectureIdentityDemo.Application.Users.AuthenticateUser
{
    public record AuthenticateUserCommand(
        string Email, 
        string Password) : ICommand<AuthenticateUserResponse>;
}

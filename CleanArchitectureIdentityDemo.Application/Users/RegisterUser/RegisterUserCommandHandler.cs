using CleanArchitectureIdentityDemo.Application.Security;

using LiteBus.Commands.Abstractions;

namespace CleanArchitectureIdentityDemo.Application.Users.RegisterUser
{
    internal sealed class RegisterUserCommandHandler(
        IAuthService authService) : ICommandHandler<RegisterUserCommand, RegisterUserResponse>
    {
        public async Task<RegisterUserResponse> HandleAsync(
            RegisterUserCommand request, 
            CancellationToken cancellationToken = default)
        {
            var token = await authService.RegisterUserAsync(request.Email, request.Password);

            return new RegisterUserResponse(token);
        }
    }
}

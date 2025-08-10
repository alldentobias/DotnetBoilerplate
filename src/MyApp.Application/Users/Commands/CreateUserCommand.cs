using MediatR;

namespace MyApp.Application.Users.Commands;

public record CreateUserCommand(string Name) : IRequest<int>;

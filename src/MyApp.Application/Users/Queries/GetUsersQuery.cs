using MediatR;
using MyApp.Domain.Entities;

namespace MyApp.Application.Users.Queries;

public record GetUsersQuery : IRequest<IEnumerable<User>>;

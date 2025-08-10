using Dapper;
using MediatR;
using System.Data;
using MyApp.Domain.Entities;

namespace MyApp.Application.Users.Queries;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IEnumerable<User>>
{
    private readonly IDbConnection _db;

    public GetUsersQueryHandler(IDbConnection db)
    {
        _db = db;
    }

    public async Task<IEnumerable<User>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var sql = "SELECT Id, Name FROM Users";
        return await _db.QueryAsync<User>(sql);
    }
}

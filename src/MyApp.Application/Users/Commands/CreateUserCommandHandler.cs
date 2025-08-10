using Dapper;
using MediatR;
using System.Data;

namespace MyApp.Application.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly IDbConnection _db;

    public CreateUserCommandHandler(IDbConnection db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var sql = @"
            INSERT INTO Users (Name)
            VALUES (@Name);
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";

        var id = await _db.ExecuteScalarAsync<int>(sql, new { request.Name });
        return id;
    }
}

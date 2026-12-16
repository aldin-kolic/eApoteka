namespace Market.Application.Modules.Users.Queries.GetById;

public sealed class GetUserByIdQuery : IRequest<GetUserByIdQueryDto>
{
    public int Id { get; init; }
}

using System;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.UserEvents.Queries;

public class GetUserEventList
{
    public class Query : IRequest<List<UserEvent>> {}

    public class Handler(AppDbContext context) : IRequestHandler<Query, List<UserEvent>>
    {
        public async Task<List<UserEvent>> Handle(Query request, CancellationToken cancellationToken)
        {
            return await context.UserEvents.ToListAsync(cancellationToken);
        }
    }
}

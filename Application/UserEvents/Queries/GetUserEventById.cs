using System;
using System.Data.Common;
using Domain;
using MediatR;
using Persistence;

namespace Application.UserEvents.Queries;

public class GetUserEventById
{
    public class Query : IRequest<UserEvent>
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDbContext context) : IRequestHandler<Query, UserEvent>
    {
        public async Task<UserEvent> Handle(Query request, CancellationToken cancellationToken)
        {
            var userEvent = await context.UserEvents.FindAsync([request.Id], cancellationToken) ?? throw new Exception("User Event not found");
            return userEvent;
        }
    }
}

using System;
using Domain;
using MediatR;
using Persistence;

namespace Application.UserEvents.Commands;

public class CreateUserEvent
{
    public class Command : IRequest<string>
    {
        public required UserEvent UserEvent { get; set; }
    }

    public class Handler(AppDbContext context) : IRequestHandler<Command, string>
    {
        public async Task<string> Handle(Command request, CancellationToken cancellationToken)
        {
            context.UserEvents.Add(request.UserEvent);
            await context.SaveChangesAsync(cancellationToken);
            return request.UserEvent.Id;
        }
    }
}

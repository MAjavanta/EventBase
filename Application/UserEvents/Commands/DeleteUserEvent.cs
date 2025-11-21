using System;
using MediatR;
using Persistence;

namespace Application.UserEvents.Commands;

public class DeleteUserEvent
{
    public class Command : IRequest
    {
        public required string Id { get; set; }
    }

    public class Handler(AppDbContext context) : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var userEvent = await context.UserEvents.FindAsync([request.Id], cancellationToken)
                ?? throw new Exception("User Event could not be found");

            context.UserEvents.Remove(userEvent);

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}

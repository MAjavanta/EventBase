using System;
using AutoMapper;
using Domain;
using MediatR;
using Persistence;

namespace Application.UserEvents.Commands;

public class EditUserEvent
{
    public class Command : IRequest
    {
        public required UserEvent UserEvent { get; set; }
    }

    public class Handler(AppDbContext context, IMapper mapper) : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var userEvent = await context.UserEvents.FindAsync([request.UserEvent.Id], cancellationToken)
                ?? throw new Exception("User Event not found");

            mapper.Map(request.UserEvent, userEvent);

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}

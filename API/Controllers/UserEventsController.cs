using Application.UserEvents.Commands;
using Application.UserEvents.Queries;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class UserEventsController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<UserEvent>>> GetUserEvents() {
            return await Mediator.Send(new GetUserEventList.Query());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserEvent>> GetUserEventById(string id)
        {
            return await Mediator.Send(new GetUserEventById.Query{Id = id});
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateUserEvent(UserEvent userEvent)
        {
            return await Mediator.Send(new CreateUserEvent.Command{UserEvent = userEvent});
        }

        [HttpPut]
        public async Task<ActionResult> EditUserEvent(UserEvent userEvent)
        {
            await Mediator.Send(new EditUserEvent.Command{UserEvent = userEvent});
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUserEvent(string id)
        {
            await Mediator.Send(new DeleteUserEvent.Command{Id = id});
            return Ok();
        }
    }
}

using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Models.Requests;

namespace UserSheduler.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var result = await _mediator
                .SendQueryAsync<GetUserByIdQuery, UserDto?>(new GetUserByIdQuery(id));

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserRequest user)
        {
            var result = await _mediator
                .SendCommandAsync<CreateUserCommand, CreateUserDto>(
                new CreateUserCommand(user.Name));

            return Ok(result);
        }

        [HttpPut()]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest user)
        {
            var result = await _mediator
                .SendCommandAsync<UpdateUserCommand, UserDto>(
                    new UpdateUserCommand(user.Id, user.Name));

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _mediator
                .SendCommandAsync<DeleteUserCommand, bool>(
                new DeleteUserCommand(id));

            return Ok(result);
        }
    }
}

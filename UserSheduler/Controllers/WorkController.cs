using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using UserSheduler.Application.Configurations;
using UserSheduler.Application.Models.Commands;
using UserSheduler.Application.Models.Queries;
using UserSheduler.Models.Requests;

namespace UserSheduler.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WorkController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IOptions<ShedulerConfiguration> _options;

    public WorkController(IMediator mediator, IOptions<ShedulerConfiguration> options)
    {
        _options = options;
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetWork(int id)
    {
        var work = await _mediator
                .SendQueryAsync<GetWorkByIdQuery, WorkDto?>(new GetWorkByIdQuery(id));

        return Ok(work);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWork(CreateWorkRequest work)
    {
        var result = await _mediator
                .SendCommandAsync<CreateWorkCommand, CreateWorkDto>(
                new CreateWorkCommand(
                    work.Title,
                    work.WorkPriority,
                    _options.Value.MaxWorksForUser));

        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateWork(UpdateWorkRequest work)
    {
        var result = await _mediator
                .SendCommandAsync<UpdateWorkCommand, WorkDto>(
                    new UpdateWorkCommand(
                        work.Id,
                        work.Title));

        return Ok(result);
    }
}

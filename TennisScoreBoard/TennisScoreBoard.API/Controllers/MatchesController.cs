using Microsoft.AspNetCore.Mvc;
using TennisScoreBoard.API.Contracts.Requests;
using TennisScoreBoard.API.Contracts.Responses;
using TennisScoreBoard.API.Mappers;
using TennisScoreBoard.BLL.Services;

namespace TennisScoreBoard.API.Controllers;

[ApiController]
[Route("matches")]
public class MatchesController(IMatchService matchService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMatchRequest request, CancellationToken cancellationToken)
    {
        var id = await matchService.CreateAsync(
            request.FirstPlayerName,
            request.SecondPlayerName,
            cancellationToken);

        return Created($"/matches/{id}", new CreateMatchResponse(id));
    }

    [HttpPost("{uuid:guid}/point")]
    public async Task<IActionResult> AddPoint(Guid uuid, [FromBody] AddPointRequest request, CancellationToken cancellationToken)
        => Ok(ScoreResponseMapper.Map(await matchService.AddPointAsync(uuid, request.Name, cancellationToken)));


    [HttpGet("{uuid:guid}")]
    public IActionResult GetScore(Guid uuid)
        => Ok(ScoreResponseMapper.Map(matchService.GetScore(uuid)));

    [HttpGet]
    public async Task<IActionResult> GetMatches(
        [FromQuery] int page = 0,
        [FromQuery(Name = "player_name")] string? playerName = null,
        CancellationToken cancellationToken = default)
    {
        var pageResult = await matchService.GetMatchesAsync(page, playerName, cancellationToken);

        return Ok(MatchListResponseMapper.Map(pageResult));
    }
}

using f26_pa1_lrballintine.Data;
using f26_pa1_lrballintine.Models;
using Microsoft.AspNetCore.Mvc;

namespace f26_pa1_lrballintine.Controllers;

[ApiController]
[Route("api")]
public class GolfersController : ControllerBase
{
    private readonly GolferStore _store;

    public GolfersController(GolferStore store)
    {
        _store = store;
    }

    // GET api/golfers - golfers not on my team (golfers.csv)
    [HttpGet("golfers")]
    public ActionResult<List<Golfer>> GetAvailable()
    {
        return _store.GetAvailable();
    }

    // GET api/team - golfers on my team (myteam.csv)
    [HttpGet("team")]
    public ActionResult<List<Golfer>> GetTeam()
    {
        return _store.GetTeam();
    }

    // POST api/team/5 - move golfer 5 onto my team
    [HttpPost("team/{id}")]
    public ActionResult<Golfer> AddToTeam(int id)
    {
        Golfer? golfer = _store.AddToTeam(id);
        if (golfer == null)
        {
            return NotFound();
        }
        return golfer;
    }

    // DELETE api/team/5 - move golfer 5 off my team, back to the golfer list
    [HttpDelete("team/{id}")]
    public ActionResult<Golfer> RemoveFromTeam(int id)
    {
        Golfer? golfer = _store.RemoveFromTeam(id);
        if (golfer == null)
        {
            return NotFound();
        }
        return golfer;
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/team-members")]
    [ApiController]
    [AllowAnonymous]
    public class TeamMembersController : ControllerBase
    {
        private readonly ITeamMemberService _teamService;

        public TeamMembersController(ITeamMemberService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveTeamMembers()
        {
            var result = await _teamService.GetActiveTeamMembersForClientAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}
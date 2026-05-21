using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.TeamMembers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Admin
{
    [Route("api/admin/team-members")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    public class AdminTeamMembersController : ControllerBase
    {
        private readonly ITeamMemberService _teamService;

        public AdminTeamMembersController(ITeamMemberService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TeamMemberFilter filter)
        {
            var result = await _teamService.GetTeamMembersForAdminAsync(filter);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _teamService.GetTeamMemberByIdAsync(id);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] TeamMemberRequest request)
        {
            var result = await _teamService.CreateTeamMemberAsync(request);
            return Ok(new { StatusCode = 201, Message = "Thêm thành viên thành công", Data = result });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] TeamMemberRequest request)
        {
            await _teamService.UpdateTeamMemberAsync(id, request);
            return Ok(new { StatusCode = 200, Message = "Cập nhật thông tin thành công" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _teamService.DeleteTeamMemberAsync(id);
            return Ok(new { StatusCode = 200, Message = "Đã chuyển thành viên vào thùng rác" });
        }

        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _teamService.RestoreTeamMemberAsync(id);
            return Ok(new { StatusCode = 200, Message = "Khôi phục thành công" });
        }
    }
}
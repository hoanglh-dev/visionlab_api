
using BusinessObject.DTOs.Member;
using BusinessObject.Services.MemberServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemberController : ControllerBase
    {
        private readonly IMemberServices _memberServices;

        public MemberController(IMemberServices memberServices)
        {
            _memberServices = memberServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMembers([FromQuery] string? memberType = null, [FromQuery] string? keyword = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _memberServices.GetAllMembers(memberType, keyword, page, pageSize);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemberById(string id)
        {
            var result = await _memberServices.GetMemberById(id);
            return this.FromResult(result);
        }

        [HttpGet("type/{memberType}")]
        public async Task<IActionResult> GetMembersByType(string memberType, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _memberServices.GetMembersByType(memberType, page, pageSize);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateMember(MemberCreateDto memberDto)
        {
            var result = await _memberServices.CreateMember(memberDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(Guid id, MemberUpdateDto memberDto)
        {
            var result = await _memberServices.UpdateMember(id, memberDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(Guid id)
        {
            var result = await _memberServices.DeleteMember(id);
            return this.FromResult(result);
        }
    }
}
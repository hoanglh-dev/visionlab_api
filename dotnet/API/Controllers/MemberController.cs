using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        public async Task<IActionResult> GetAllMembers([FromQuery] string? memberType = null, [FromQuery] string? keyword = null)
        {
            var result = await _memberServices.GetAllMembers(memberType, keyword);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemberById(string id)
        {
            var result = await _memberServices.GetMemberById(id);
            return Ok(result);
        }

        [HttpGet("type/{memberType}")]
        public async Task<IActionResult> GetMembersByType(string memberType)
        {
            var result = await _memberServices.GetMembersByType(memberType);
            return Ok(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateMember(MemberCreateDto memberDto)
        {
            var result = await _memberServices.CreateMember(memberDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(Guid id, MemberUpdateDto memberDto)
        {
            var result = await _memberServices.UpdateMember(id, memberDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(Guid id)
        {
            var result = await _memberServices.DeleteMember(id);
            return Ok(result);
        }
    }
}

using BusinessObject.DTOs.PublicationType;
using BusinessObject.Services.PublicationTypeServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicationTypeController : ControllerBase
    {
        private readonly IPublicationTypeServices _publicationTypeServices;

        public PublicationTypeController(IPublicationTypeServices publicationTypeServices)
        {
            _publicationTypeServices = publicationTypeServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPublicationTypes([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _publicationTypeServices.GetAllPublicationTypes(page, pageSize);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPublicationTypeById(Guid id)
        {
            var result = await _publicationTypeServices.GetPublicationTypeById(id);
            return this.FromResult(result);
        }

        [HttpGet("name/{typeName}")]
        public async Task<IActionResult> GetPublicationTypeByName(string typeName)
        {
            var result = await _publicationTypeServices.GetPublicationTypeByName(typeName);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePublicationType(PublicationTypeCreateDto typeDto)
        {
            var result = await _publicationTypeServices.CreatePublicationType(typeDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublicationType(Guid id, PublicationTypeDto typeDto)
        {
            var result = await _publicationTypeServices.UpdatePublicationType(id, typeDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublicationType(Guid id)
        {
            var result = await _publicationTypeServices.DeletePublicationType(id);
            return this.FromResult(result);
        }
    }
}
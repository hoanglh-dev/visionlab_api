using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BusinessObject.Services.PublicationTypeServices;
using BusinessObject.DTOs.PublicationType;
using Microsoft.AspNetCore.Authorization;

namespace API.Controller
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
        public async Task<IActionResult> GetAllPublicationTypes()
        {
            var result = await _publicationTypeServices.GetAllPublicationTypes();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPublicationTypeById(Guid id)
        {
            var result = await _publicationTypeServices.GetPublicationTypeById(id);
            return Ok(result);
        }

        [HttpGet("name/{typeName}")]
        public async Task<IActionResult> GetPublicationTypeByName(string typeName)
        {
            var result = await _publicationTypeServices.GetPublicationTypeByName(typeName);
            return Ok(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePublicationType(PublicationTypeCreateDto typeDto)
        {
            var result = await _publicationTypeServices.CreatePublicationType(typeDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublicationType(Guid id, PublicationTypeDto typeDto)
        {
            var result = await _publicationTypeServices.UpdatePublicationType(id, typeDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublicationType(Guid id)
        {
            var result = await _publicationTypeServices.DeletePublicationType(id);
            return Ok(result);
        }
    }
}
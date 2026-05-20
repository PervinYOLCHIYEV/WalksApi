using System.Net;
using System.Runtime.InteropServices;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWalks.CustomActionFilters;
using TestWalks.Data;
using TestWalks.Models.Domain;
using TestWalks.Models.DTO;
using TestWalks.Repositories;

namespace TestWalks.Controllers
{
    //api/walks
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IWalkRepository walkRepository;
        private readonly IMapper mapper;

        public WalksController( IMapper mapper , IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }

        //Create Walk
        //POST : https://localhost:portnumber/api/walks
        [HttpPost]
        [ValidateModelAttribute]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)

        {
            
                //Map DTO to Domain Model
                var walkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
                await walkRepository.CreateAsync(walkDomainModel);

                //Map Domain Model to DTO
                var walkdto = mapper.Map<WalkDto>(walkDomainModel);
                return CreatedAtAction(nameof(GetById), new { id = walkDomainModel.Id }, walkdto);
            

        }

        //GET Walks
        //GET : https://localhost:portnumber/api/walks?filterOn=Name&filterQuery=Track&sortBy=Name&isAscending=true&pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 1000)
        {
                var walksDomainModel = await walkRepository.GetAllAsync(filterOn, filterQuery, sortBy,
                    isAscending ?? true, pageNumber, pageSize);

            
      
                //Map Domain Model to DTO
                return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }

        //GET Walk by Id
        //GET : https://localhost:portnumber/api/walks/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomainModel = await walkRepository.GetByIdAsync(id);
            if (walkDomainModel == null)
            {
                return NotFound();
            }
            var walkdto =mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkdto);
        }

        //Update Walk by Id
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModelAttribute]
        public async Task<IActionResult> Update([FromRoute] Guid id ,UpdateWalkRequestDto updateWalkRequestDto)
        {
            
                //Map DTO to Domain Model
                var walkDomainModel = mapper.Map<Walk>(updateWalkRequestDto);

                walkDomainModel = await walkRepository.UpdateAsync(id, walkDomainModel);
                if (walkDomainModel == null)
                {
                    return NotFound();
                }

                // Map Domain Model to DTO 
                var walkdto = mapper.Map<WalkDto>(walkDomainModel);
                return Ok(walkdto);
            
        }

        //Delete a Walk by Id
        // DELETE: https://localhost:portnumber/api/walks/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id )
        {
            var deletedWalkDomainModel = walkRepository.DeletAsync(id);
            if(deletedWalkDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain Model to DTO
            var walkdto = mapper.Map<WalkDto>(deletedWalkDomainModel);
            return Ok(walkdto); 
        }



    }
}

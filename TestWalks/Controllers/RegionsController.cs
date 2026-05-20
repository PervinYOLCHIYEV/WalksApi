using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using TestWalks.CustomActionFilters;
using TestWalks.Data;
using TestWalks.Models.Domain;
using TestWalks.Models.DTO;
using TestWalks.Repositories;

namespace TestWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class RegionsController : ControllerBase
    {
        private readonly TestWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;  ///why? what is this one why we write ,<RegionsController>?

        public RegionsController(TestWalksDbContext testWalksDbContext , 
            IRegionRepository regionRepository, 
            IMapper mapper ,ILogger<RegionsController> logger)
        {
            this.dbContext = testWalksDbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        //GET : https://localhost:portnumber/api/regions
        //Get all Walks
        [HttpGet]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            //logger.LogInformation("GetAllRegions Action Method was Invoked"); //?

            //logger.LogWarning("This is a warning log");

            //logger.LogError("This is a error log ");

                var regions = await regionRepository.GetAllAsync();

                //return DTOs 

                //logger.LogWarning($"Finished GetAllRegions request with data :{JsonSerializer.Serialize(regions)}");//why serializer? why we write like this one ?
                //When logging complex objects(like a list of regions), ToString() only prints the class name :

                return Ok(mapper.Map<List<RegionDto>>(regions));  // <destination>  and (source)
            

            
        }


        [HttpGet]
        [Route("{id:guid}")]

        [Authorize(Roles = "Reader")]

        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var region = await regionRepository.GetByIdAsync(id);
            if (region == null)
            {
                return NotFound();
            }
            //Mapoing Domain model to DTO and return to user
            return Ok(mapper.Map<RegionDto>(region));
        }

        //POST : https://localhost:portnumber/api/regions
        //POST :To create new Region 
        [HttpPost]
        [ValidateModelAttribute]

        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto regionRequestDto)
        {
           

                //Map or convert the DTO to Domain model
                var region = mapper.Map<Region>(regionRequestDto);
                //Use domain model to create Region
                region = await regionRepository.CreateAsync(region);
                //Map Domain model back to DTO
                var regionDto = mapper.Map<RegionDto>(region);
                return CreatedAtAction(nameof(GetById), new { id = region.Id }, regionDto);
            
        }

        //PUT : https://localhost:portnumber/api/regions/{id}
        //PUT To update the region 
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModelAttribute]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id , [FromBody] UpdateRegionRequestDto updateRegionRequestDto )
        {
            

                //Map DTO to Domain model
                var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);
                //Check if region exists in database or not
                regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);

                if (regionDomainModel == null)
                {
                    return NotFound();
                }

                // Convert Domain model  to DTO
                var regiondto = mapper.Map<RegionDto>(regionDomainModel);
                return Ok(regiondto);
            
        }


        //DELETE : https://localhost:portnumber/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer,Reader")]
        public async  Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomainModel = await regionRepository.DeleteAsync(id);
            if (regionDomainModel == null)
            {
                return NotFound();
            }
            //return deleted object back to user 
            var regionDto = mapper.Map<RegionDto>(regionDomainModel);
            return Ok(regionDto);
        }
    }
}

using AutoMapper;
using TestWalks.Models.Domain;
using TestWalks.Models.DTO;

namespace TestWalks.Mappings
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<AddRegionRequestDto, Region>().ReverseMap();
            CreateMap<UpdateRegionRequestDto, Region>().ReverseMap();
            CreateMap<Walk,AddWalkRequestDto>().ReverseMap();
            CreateMap<Walk,WalkDto>().ReverseMap();
            CreateMap<Walk, UpdateWalkRequestDto>().ReverseMap();
            CreateMap<Difficulty, DifficultyDto>().ReverseMap();

             
            //.ForMember(x=> x.Name , opt => opt.MapFrom(x=>x.FullName))
            //.ReverseMap();
            //In the case wher we have the the Name in Region and the Fullname in RegionDto we can use the above code to map them correctly

        }
    }
}

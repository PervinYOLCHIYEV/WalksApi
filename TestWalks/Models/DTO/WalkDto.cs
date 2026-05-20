using TestWalks.Models.Domain;

namespace TestWalks.Models.DTO
{
    public class WalkDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double LengthInKm { get; set; }
        public string Description { get; set; }
        public string? WalkImageUrl { get; set; }
        //public Guid RegionId { get; set; }
        //public Guid DifficultyId { get; set; }

        //Navvigation Properties  and because we already have the ID inside of the DTOs no need to keep there the RegionId and DifficultyId
        public RegionDto Region { get; set; }
        public DifficultyDto Difficulty { get; set; }
    }
}

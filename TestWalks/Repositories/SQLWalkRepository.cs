using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TestWalks.Data;
using TestWalks.Models.Domain;

namespace TestWalks.Repositories
{
    public class SQLWalkRepository: IWalkRepository
    {
        private readonly TestWalksDbContext dbContext;

        public SQLWalkRepository(TestWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null, string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 1000)
        {

            var walks = dbContext.Walks.Include("Region").Include("Difficulty").AsQueryable();
            //filtering
            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = walks.Where(x => x.Name.Contains(filterQuery));
                }
            }
            //sorting 
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
                else if (sortBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.LengthInKm) : walks.OrderByDescending(x => x.LengthInKm);
                }
            }

            //pagination
            var skipresults = (pageNumber - 1) * pageSize;
            return await walks.Skip(skipresults).Take(pageSize).ToListAsync();
            //Include(x=>x.Region).Include(x=>x.Difficulty).ToListAsync();
        }


        public async Task<Walk?> GetByIdAsync(Guid id)
        {

           return await dbContext.Walks.Include("Difficulty").Include("Region").FirstOrDefaultAsync(x => x.Id == id);
            
        }

        public async Task<Walk?> UpdateAsync(Guid id ,Walk walk)
        {
            var existingWalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (existingWalk == null)
            {
                return null;
            }
            existingWalk.Name = walk.Name;
            existingWalk.LengthInKm = walk.LengthInKm;
            existingWalk.Description = walk.Description;
            existingWalk.WalkImageUrl = walk.WalkImageUrl;
            existingWalk.RegionId = walk.RegionId;
            existingWalk.DifficultyId = walk.DifficultyId;
            await dbContext.SaveChangesAsync();
            return existingWalk;
        }

        public async  Task<Walk?> DeletAsync(Guid id)
        {
            var existingDomainModel = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (existingDomainModel == null)
            {
                return null;
            }

            dbContext.Walks.Remove(existingDomainModel);
            await dbContext.SaveChangesAsync();
            return existingDomainModel;
        }

    }
}

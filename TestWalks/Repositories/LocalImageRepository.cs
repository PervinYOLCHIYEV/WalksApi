using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TestWalks.Data;
using TestWalks.Models.Domain;
using TestWalks.Repositories;

namespace TestWalks.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment; //why we need what is this one ? 
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly TestWalksDbContext dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            TestWalksDbContext dbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor; //why ? what is this one doing there ?
            this.dbContext = dbContext;
        }

        //WE WILL UPLOAD IMAGES TO THE LOCAL FOLDER IN OUR SOLUTION . Because we dont have any cloud 
        public async Task<Image> Upload(Image image)
        {
            //This line creates the full physical path on the server where the uploaded file will be saved.
            //webHostEnvironment.ContentRootPath → the root folder of your project

            var localFilePath = Path.Combine(webHostEnvironment.ContentRootPath, "Images",
                 $"{image.FileName}{image.FileExtension}");


            //Upload Image to Local path
            //FileStream(localFilePath, FileMode.Create)
            //Creates a new empty file at localFilePath
            //Opens a “stream” (like a pipe) so you can write data into the file
            //FileMode.Create → if the file exists, overwrite it; if not, create a new file
            //await image.File.CopyToAsync(stream)
            //image.File is the uploaded file(IFormFile)
            //Copies the content of the uploaded file into the FileStream(the empty file we just created)
            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);



            // https://localhost:1234/images/image.jpg
            //This line creates a public URL that frontend can use to access the uploaded file.
            //HttpContext.Request.Scheme → http or https
            //HttpContext.Request.Host → localhost: 1234(or your domain)
            // / Images / ... → folder exposed as static files in the server
            // ${image.FileName}{image.FileExtension} → the actual file name

            var urlFilePath = $"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}{httpContextAccessor.HttpContext.Request.PathBase}/Images/{image.FileName}{image.FileExtension}";
            image.FilePath = urlFilePath;

            //Add images to Imagestable
            await dbContext.Images.AddAsync(image);
            await dbContext.SaveChangesAsync();
            return image;



        }
    }
}







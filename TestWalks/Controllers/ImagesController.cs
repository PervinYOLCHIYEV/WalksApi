using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestWalks.Models.Domain;
using TestWalks.Models.DTO;
using TestWalks.Repositories;

namespace TestWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {

        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        //POST : api/Images/Upload
        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request)//Why FromForm?
        {
            ValidateFileUpload(request);
            if (ModelState.IsValid)
            {
                //Convert DTO to domain model
                var imageDomainModel = new Image
                {
                    File = request.File,
                    FileExtension = Path.GetExtension(request.File.FileName),
                    FileSizeInBytes = request.File.Length,
                    FileName = request.FileName,
                    Description = request.Description
                };

                // Use Repository to upload Image 
                await imageRepository.Upload(imageDomainModel);
                ///????
                return Ok(imageDomainModel);
            }

            return BadRequest(ModelState);
        }

        private void ValidateFileUpload(ImageUploadRequestDto request)
        {

            var allowedExtensions = new string[] { ".jpg", ".jpeg", ".png" };

            if (!allowedExtensions.Contains(Path.GetExtension(request.File.FileName)))  //whty we are writing that the File.FileName ??
            {
               
                ModelState.AddModelError("file", "Unsupported file extension . Only .jpg , .png , .jpeg files are allowed.");  //what is this one ??

            }

            //

            if (request.File.Length > 10485760)
            {
                ModelState.AddModelError("file", "File size more than 10MB , please upload a smaller size file ."); //why modelstate? not using just exception class ?  is 
            }
        }


        //check if file is null
        //if (request.File == null || request.File.Length == 0)
        //{
        //    ModelState.AddModelError("File", "File is required.");
        //    return;
        //}
        //check file size (e.g., max 5MB)
        //if (request.File.Length > 5 * 1024 * 1024)
        //{
        //    ModelState.AddModelError("File", "File size should not exceed 5MB.");
        //    return;
        //}
        //check file type (e.g., only allow jpg, png)
        //var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        //var fileExtension = Path.GetExtension(request.File.FileName).ToLower();
        //if (!allowedExtensions.Contains(fileExtension))
        //{
        //    ModelState.AddModelError("File", "Only JPG and PNG files are allowed.");
        //    return;
        //}
    }
} 

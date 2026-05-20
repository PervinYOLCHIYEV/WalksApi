using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;

namespace TestWalks.Models.Domain
{
    public class Image
    {
        public Guid Id { get; set; }

        //why IFormFile? 
        //Why notmapped ? 
        [NotMapped]
        public IFormFile File { get; set; }

        public string FileName { get; set; }

        public string? Description { get; set; }

        public string FileExtension { get; set; }

        public long FileSizeInBytes { get; set; }

        public string FilePath { get; set; }
    }
}

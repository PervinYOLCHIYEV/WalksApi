using System.Net;
using TestWalks.Models.Domain;

namespace TestWalks.Repositories
{
    public interface IImageRepository
    {
        Task<Image> Upload(Image image);

    }
}

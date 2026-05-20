using Microsoft.AspNetCore.Mvc;

namespace TestWalksUI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public RegionsController(IHttpClientFactory httpClientFactory )
        {
            this.httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()  // why return Viev ?
        {
            try
            {
                //Get All regions from Web API

                var client = httpClientFactory.CreateClient();

                var httpResponseMessage = await client.GetAsync("https://localhost:7096/api/regions");

                httpResponseMessage.EnsureSuccessStatusCode();

               var strngResponseBody = await httpResponseMessage.Content.ReadAsStringAsync();
                ViewBag.Response = strngResponseBody;

            }
            catch (Exception ex)
            {
                //log  the exception
                throw;
            }
            return View();
        }
    }
}

using apitest2.Service;
using Microsoft.AspNetCore.Mvc;
using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace apitest2.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SongController : ControllerBase
    {
        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string ytVideoId)
        {
            SongService songService = new SongService();
            GoogleDriveUploaderService driveUploaderService = new GoogleDriveUploaderService();

            songService.DownloadYoutubeVideoAsync(ytVideoId);

            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();

            var env = app.Services.GetRequiredService<IWebHostEnvironment>();
            var root = env.ContentRootPath;

            var mediaFiles = Directory.GetFiles(root + "/Media");

            driveUploaderService.UploadFile(mediaFiles[^1]);
        }
    }
}

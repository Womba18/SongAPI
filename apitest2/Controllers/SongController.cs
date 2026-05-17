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
        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string songId)
        {
            SongService songService = new SongService();
            GoogleDriveUploaderService uploader = new GoogleDriveUploaderService();

            songService.DownloadYoutubeVideoAsync(songId);

            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();

            var env = app.Services.GetRequiredService<IWebHostEnvironment>();
            var root = env.ContentRootPath;

            var mediaFiles = Directory.GetFiles(root + "/Media");

            GoogleDriveUploaderService driveUploader = new GoogleDriveUploaderService();
            driveUploader.UploadFile(mediaFiles[^1]);
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

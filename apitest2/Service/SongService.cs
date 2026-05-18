using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace apitest2.Service
{
    public class SongService
    {
        public async void DownloadYoutubeVideoAsync(string ytVideoId)
        {
            try
            {
                var youtube = new YoutubeClient();
                var manifest = await youtube.Videos.Streams.GetManifestAsync(ytVideoId);

                var streamInfo = manifest
                    .GetVideoStreams()
                    .Where(s => s.Container == Container.Mp4)
                    .GetWithHighestVideoQuality();

                var stream = await youtube.Videos.Streams.GetAsync(streamInfo);
                await youtube.Videos.Streams.DownloadAsync(streamInfo, $"Media/{ytVideoId}.{streamInfo.Container}");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

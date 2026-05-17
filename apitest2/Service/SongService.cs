using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace apitest2.Service
{
    public class SongService
    {
        public async void DownloadYoutubeVideoAsync(string songId)
        {
            try
            {
                var youtube = new YoutubeClient();
                var manifest = await youtube.Videos.Streams.GetManifestAsync(songId);

                var streamInfo = manifest
                    .GetVideoStreams()
                    .Where(s => s.Container == Container.Mp4)
                    .GetWithHighestVideoQuality();

                var stream = await youtube.Videos.Streams.GetAsync(streamInfo);
                await youtube.Videos.Streams.DownloadAsync(streamInfo, $"Media/{songId}.{streamInfo.Container}");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

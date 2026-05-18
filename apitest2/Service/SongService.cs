using YoutubeExplode;
using YoutubeExplode.Videos.Streams;

namespace apitest2.Service
{
    public class SongService
    {
        public async void DownloadYoutubeVideoAsync(string ytVideoId)
        {
            var youtube = new YoutubeClient();
            var manifest = await youtube.Videos.Streams.GetManifestAsync(ytVideoId);

            var streamInfo = manifest
                .GetVideoStreams()
                .Where(s => s.Container == Container.Mp4)
                .GetWithHighestVideoQuality();

            await youtube.Videos.Streams.DownloadAsync(streamInfo, $"Media/{ytVideoId}.{streamInfo.Container}");
        }
    }
}

using laba5.Russian;
using laba5.AbstractFactory;

namespace laba5.Russian
{
    public class RussianMovieFactory : IMovieFactory
    {
        public IAudioTrack CreateAudioTrack() => new RussianAudio();
        public ISubtitleFile CreateSubtitleFile() => new RussianSubtitle();
    }
}

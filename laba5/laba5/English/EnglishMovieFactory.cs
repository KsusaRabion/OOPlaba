using laba5.AbstractFactory;

namespace laba5.English
{
    public class EnglishMovieFactory : IMovieFactory
    {
        public IAudioTrack CreateAudioTrack() => new EnglishAudio();
        public ISubtitleFile CreateSubtitleFile() => new EnglishSubtitle();
    }
}

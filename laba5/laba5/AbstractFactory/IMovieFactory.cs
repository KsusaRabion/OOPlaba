using laba5;

namespace laba5.AbstractFactory
{
    public interface IMovieFactory
    {
        IAudioTrack CreateAudioTrack();
        ISubtitleFile CreateSubtitleFile();
    }
}

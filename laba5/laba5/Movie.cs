using laba5.AbstractFactory;

namespace laba5
{
    public class Movie
    {
        private readonly IAudioTrack _audio;
        private readonly ISubtitleFile _subtitle;

        public Movie(IMovieFactory factory)
        {
            _audio = factory.CreateAudioTrack();
            _subtitle = factory.CreateSubtitleFile();
        }

        public string GetMovieInfo(string title)
        {
            return $"Фильм: {title}\n" +
                   $"Аудио: {_audio.GetAudioLanguage()}\n" +
                   $"Субтитры: {_subtitle.GetSubtitleLanguage()}";
        }
    }
}

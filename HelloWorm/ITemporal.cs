using System.ComponentModel;

namespace ei8.Prototypes.HelloWorm
{
    public interface ITemporal : INotifyPropertyChanged
    {
        bool CanPlay { get; }

        bool CanStop { get; }

        bool IsPlaying { get; }

        int TimerResolution { get; set; }

        void Play();

        void Stop();
    }

    public interface ITemporalProcess : ITemporal
    {
        void ProcessTick();
    }
}

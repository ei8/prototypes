using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ei8.Prototypes.HelloWorm
{
    public abstract class TemporalProcessBase : ITemporalProcess
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged
        (
            [CallerMemberName]
            string? propertyName = null
        ) =>
            this.PropertyChanged?.Invoke
            (
                this,
                new(propertyName)
            );

        public virtual void Play()
        {
            this.IsPlaying = true;
        }

        public abstract void ProcessTick();

        public virtual void Stop()
        {
            this.IsPlaying = false;
        }

        public bool CanPlay => !this.IsPlaying;

        public bool CanStop => this.IsPlaying;

        public bool IsPlaying
        {
            get;
            protected set
            {
                if (field != value)
                {
                    field = value;
                    this.OnPropertyChanged();
                    this.OnPropertyChanged(nameof(TemporalProcessBase.CanPlay));
                    this.OnPropertyChanged(nameof(TemporalProcessBase.CanStop));
                }
            }
        }

        public int TimerResolution
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    this.OnPropertyChanged();
                }
            }
        }
    }
}

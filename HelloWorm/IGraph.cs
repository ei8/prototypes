using ei8.Cortex.Coding.d23;

namespace ei8.Prototypes.HelloWorm
{
    public interface IGraph : ITemporalProcess
    {
        event EventHandler<ActivityLoggedEventArgs> ActivityLogged;
        event EventHandler Reloaded;
        void Reload();
        GraphSettings Settings { get; }
        ISpikable Spikable { get; }
    }
}

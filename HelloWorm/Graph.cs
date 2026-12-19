using ei8.Cortex.Coding.d23;
using ei8.Cortex.Coding.Spiker;
using System.Collections.Concurrent;
using System.ComponentModel;

namespace ei8.Prototypes.HelloWorm
{
    public class Graph : TemporalProcessBase, IGraph
    {
        public event EventHandler? Reloaded;
        public event EventHandler<ActivityLoggedEventArgs>? ActivityLogged;

        private readonly ConcurrentDictionary<Guid, NeuronSpikeInfo> spikes;
        private readonly GraphSettings settings;

        public Graph(ISpikable spikable)
        {
            this.Spikable = spikable;
            this.Spikable.Triggered += this.Spikable_Triggered;
            this.Spikable.Fired += this.Spikable_Fired;

            this.spikes = new();
            this.settings = new()
            {
                ShortenMirrorTags = true,
                SustainTriggered = false,
                SustainFired = true
            };

            this.PropertyChanged += this.Graph_PropertyChanged;
        }

        private void Graph_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(this.IsPlaying):
                    if (this.IsPlaying)
                        this.spikes.Clear();
                    break;
            }
        }

        private void OnActivityLogged(ActivityLoggedEventArgs e)
        {
            if (
                this.ActivityLogged != null &&
                this.spikes.TryGetAdd(
                    e.NeuronId, 
                    id => new NeuronSpikeInfo(id, NeuronStatusValue.NotSet, DateTime.Now), 
                    out NeuronSpikeInfo? sui
                )
            )
            {
                sui.Status = e.NewStatus;
                sui.Timestamp = DateTime.Now;
                this.ActivityLogged(this, e);
            }
        }

        private void Spikable_Fired(object? sender, FiredEventArgs e)
        {
            if (this.IsPlaying)
                this.OnActivityLogged(
                    new ActivityLoggedEventArgs(
                        e.FireInfo.Triggers.Select(t => t.PresynapticId),
                        e.FireInfo.Target.Id,
                        NeuronStatusValue.Fired
                    )
                );
        }

        private void Spikable_Triggered(object? sender, TriggeredEventArgs e)
        {
            if (this.IsPlaying)
                this.OnActivityLogged(
                    new ActivityLoggedEventArgs(
                        e.ReflexArc.Any() ? [e.ReflexArc.Last().Target.Id] : Enumerable.Empty<Guid>(),
                        e.Target.Id,
                        NeuronStatusValue.Triggered
                    )
                );
        }

        public override void ProcessTick()
        {
            if (this.IsPlaying)
            {
                var activeSpikes = this.spikes.Where(s => s.Value.Status != NeuronStatusValue.NotSet);

                foreach (var spike in activeSpikes)
                {
                    if (spike.Value.Status == NeuronStatusValue.FiredPreviously || spike.Value.Status == NeuronStatusValue.TriggeredPreviously)
                    {
                        if (DateTime.Now.Subtract(spike.Value.Timestamp).TotalSeconds > (
                                (this.settings.ResetPeriod + this.settings.SustainPeriod) / 1000
                            )
                        )
                            this.OnActivityLogged(new ActivityLoggedEventArgs(Enumerable.Empty<Guid>(), spike.Key, NeuronStatusValue.NotSet));
                    }
                    else if (DateTime.Now.Subtract(spike.Value.Timestamp).TotalSeconds > (this.settings.ResetPeriod / 1000))
                    {
                        if (spike.Value.Status == NeuronStatusValue.Triggered && this.settings.SustainTriggered)
                            this.OnActivityLogged(new ActivityLoggedEventArgs(Enumerable.Empty<Guid>(), spike.Key, NeuronStatusValue.TriggeredPreviously));
                        else if (spike.Value.Status == NeuronStatusValue.Fired && this.settings.SustainFired)
                            this.OnActivityLogged(new ActivityLoggedEventArgs(Enumerable.Empty<Guid>(), spike.Key, NeuronStatusValue.FiredPreviously));
                        else
                            this.OnActivityLogged(new ActivityLoggedEventArgs(Enumerable.Empty<Guid>(), spike.Key, NeuronStatusValue.NotSet));
                    }
                }
            }
        }

        public void Reload()
        {
            this.Reloaded?.Invoke(this, EventArgs.Empty);
        }

        public GraphSettings Settings => this.settings;

        public ISpikable Spikable { get; }
    }
}

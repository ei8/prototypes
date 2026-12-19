using ei8.Cortex.Coding;
using ei8.Cortex.Coding.d23;
using ei8.Cortex.Coding.Spiker;
using NLog;

namespace ei8.Prototypes.HelloWorm
{
    public class Worksheet : SpikableBase, ICreatable, ILocated, INetworkLoadable
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        public Point Location { get; set; }
        public required IComposite? Parent { get; set; }
        public required string Name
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

        public Worksheet(ISpikeService spikeService) : base(spikeService)
        {
            this.RefractoryPeriod = Constants.Worm.InitialRefractoryPeriod;
            this.RelatedSpikesPeriod = Constants.Worm.InitialRelatedSpikesPeriod;
            this.Location = new Point(0, 0);
            this.SubscribeReporting(
                this.spikeService,
                Worksheet.logger,
                (s, e) => this.OnTriggered(e),
                (s, e) => this.OnFired(e)
            );
        }

        public void Initialize(string name, IComposite parent)
        {
            this.Name = name;
            this.Parent = parent;
        }

        public void Load(ReadOnlyNetwork network)
        {
            this.network.AddReplaceItems(network);
        }
    }
}

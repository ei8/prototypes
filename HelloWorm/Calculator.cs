using ei8.Cortex.Coding.d23;
using ei8.Cortex.Coding.d23.Process;
using ei8.Cortex.Coding.d23.Process.Operation;
using neurUL.Common;
using NLog;
using System.Collections.Specialized;

namespace ei8.Prototypes.HelloWorm
{
    public class Calculator : TemporalProcessBase, IComposite, INamed
    {
        public enum OperationValue
        {
            Addition,
            Subtraction,
            Multiplication,
            Division
        }

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        public event NotifyCollectionChangedEventHandler? NotifyCollectionChanged;

        private readonly IList<IComponent> components;
        private IProcess? process;
        private readonly IServiceProvider serviceProvider;
        
        public Calculator(IServiceProvider serviceProvider)
        {
            this.Operation = OperationValue.Addition;
            this.components = [];

            this.serviceProvider = serviceProvider;

            this.TimerResolution = 500;
        }

        public void Add(IComponent component)
        {
            this.components.Add(component);

            if (component is ISpikable spikable)
                spikable.Fired += this.Spikable_Fired;

            this.NotifyCollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add,
                    component
                )
            );
        }

        public void Clear()
        {
            if (this.IsPlaying)
                throw new InvalidOperationException("Cannot 'Clear' while Calculator is in progress (IsPlayng = true).");

            this.Operand1 = this.Operand2 = null;
            this.ClearResults();
        }

        private void ClearResults() => this.UpdateResults(null);

        public override void Play()
        {
            ArgumentNullException.ThrowIfNull(this.Operand1);
            ArgumentNullException.ThrowIfNull(this.Operand2);
            ArgumentNullException.ThrowIfNull(this.Spikable);

            switch (this.Operation)
            {
                case OperationValue.Addition:
                    this.process = 
                        frmTree.CreateDynamicAddition
                        (
                            this.Spikable.Network,
                            this.Operand1.Value,
                            this.Operand2.Value,
                            (p) =>
                            {
                                this.Stop();

                                var s = Addition.WorkingMemoryInfo.GetResultNeurons(p.WorkingMemory);
                                this.UpdateResults(int.Parse(string.Join(string.Empty, s.Reverse().Select(s => s.Tag.Last())), System.Globalization.NumberStyles.BinaryNumber));
                            }
                        );
                    break;
                case OperationValue.Subtraction:
                    this.process = 
                        frmTree.CreateDynamicSubtraction
                        (
                            this.Spikable.Network,
                            this.Operand1.Value,
                            this.Operand2.Value,
                            (p) =>
                            {
                                this.Stop();

                                var s = Subtraction.WorkingMemoryInfo.GetResultNeurons(p.WorkingMemory);
                                this.UpdateResults(int.Parse(string.Join(string.Empty, s.Reverse().Select(s => s.Tag.Last())), System.Globalization.NumberStyles.BinaryNumber));
                            }
                        );
                    break;
                case OperationValue.Multiplication:
                    this.process =
                        frmTree.CreateDynamicMultiplication
                        (
                            this.Spikable.Network,
                            this.Operand1.Value,
                            this.Operand2.Value,
                            (dm) =>
                            {
                                this.Stop();

                                var p = dm.WorkingMemory.Product.Value.Items.Select(c => c.Neuron);

                                this.UpdateResults(int.Parse(string.Join(string.Empty, p.Reverse().Select(s => s.Tag.Last())), System.Globalization.NumberStyles.BinaryNumber));
                            }
                        );
                    break;
                case OperationValue.Division:
                    this.process =
                        frmTree.CreateDynamicDivision
                        (
                            this.Spikable.Network,
                            this.Operand1.Value,
                            this.Operand2.Value,
                            (dm) =>
                            {
                                ArgumentNullException.ThrowIfNull(dm.WorkingMemory.CurrentDividend);

                                this.Stop();

                                var quotient = dm.WorkingMemory.Quotient.Value.Items.Select(s => s.Neuron.Tag[^1].ToString());
                                var remainder = dm.WorkingMemory.CurrentDividend.Items.Reverse().Select(s => s.Neuron.Tag[^1].ToString());

                                this.UpdateResults
                                (
                                    int.Parse(string.Join(string.Empty, quotient), System.Globalization.NumberStyles.BinaryNumber),
                                    int.Parse(string.Join(string.Empty, remainder), System.Globalization.NumberStyles.BinaryNumber)
                                );
                            }
                        );
                    break;
            }

            if (this.process != null)
            {
                this.ClearResults();
                base.Play();
            }
        }

        private void UpdateResults
        (
            int? result1,
            int? result2 = null
        )
        {
            this.Result = result1;
            this.Result2 = result2;
        }

        public override void ProcessTick()
        {
            ArgumentNullException.ThrowIfNull(this.process);
            ArgumentNullException.ThrowIfNull(this.Spikable);

            this.Spikable.Spike
            (
                [.. this.process.GetCurrent()]
            );
        }

        public void Remove(IComponent component)
        {
            this.components.Remove(component);
     
            this.NotifyCollectionChanged?.Invoke(
                this, 
                new NotifyCollectionChangedEventArgs(
                     NotifyCollectionChangedAction.Remove,
                     component
                )
            );
        }

        private void Spikable_Fired(object? sender, Cortex.Coding.Spiker.FiredEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(this.process);

            Calculator.logger.Log
            (
                LogLevel.Info,
                new LogMessageGenerator
                (
                    () => PerfExtensionMethods.LogFire(e.FireInfo.Target)
                )
            );

            this.process.HandleFire(e.FireInfo.Target);
        }

        public IEnumerable<IComponent> Components => this.components;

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

        public int? Operand1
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

        public int? Operand2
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

        public OperationValue Operation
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

        public required IComposite? Parent { get; set; }

        public int? Result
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

        public int? Result2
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

        private ISpikable? Spikable => 
            this.components.Any() ?
            this.components[0] as ISpikable :
            null; 
    }
}

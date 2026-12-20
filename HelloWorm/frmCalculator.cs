using System.ComponentModel.Design;
using WeifenLuo.WinFormsUI.Docking;

namespace ei8.Prototypes.HelloWorm
{
    public partial class frmCalculator : DockContent, IComponentForm<Calculator>
    {
        private BindingSource? resultBindingSource;
        private BindingSource? result2BindingSource;

        public frmCalculator(ISelectionService selectionService)
        {
            InitializeComponent();
        }

        // Source - https://stackoverflow.com/a/47840884
        // Posted by WeskerTyrant
        // Retrieved 2026-12-13, License - CC BY-SA 3.0
        // TODO: create extension method
        private static void AddRadioCheckedBinding<T>
        (
            RadioButton radio,
            object dataSource,
            string dataMember,
            T trueValue
        )
        {
            var binding =
                new Binding
                (
                    nameof(RadioButton.Checked),
                    dataSource,
                    dataMember,
                    true,
                    DataSourceUpdateMode.OnPropertyChanged
                );
            binding.Parse +=
                (s, a) =>
                    {
                        if (a.Value != null && (bool)a.Value)
                            a.Value = trueValue;
                    };
            binding.Format +=
                (s, a) => a.Value = ((T)a.Value!).Equals(trueValue);
            radio.DataBindings.Add(binding);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ArgumentNullException.ThrowIfNull(this.TypedComponent);

            this.TypedComponent.Clear();
        }

        private void calculator_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(sender);
            var calculator = (Calculator)sender;

            switch (e.PropertyName)
            {
                case nameof(Calculator.TimerResolution):
                    this.timer1.Interval = calculator.TimerResolution;
                    break;
                case nameof(Calculator.IsPlaying):
                    if (calculator.IsPlaying)
                        this.timer1.Start();
                    else
                        this.timer1.Stop();
                    break;
                case nameof(Calculator.Result):
                    if (this.resultBindingSource != null)
                        this.Invoke(() => this.resultBindingSource.ResetBindings(false));
                    break;
                case nameof(Calculator.Result2):
                    if (this.result2BindingSource != null)
                        this.Invoke(() => this.result2BindingSource.ResetBindings(false));
                    break;
            }
        }

        private void frmCalculator_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.TypedComponent != null)
            {
                this.TypedComponent.ProcessTick();
            }
        }

        public object? Component => this.TypedComponent;

        public Calculator? TypedComponent
        {
            get;
            set
            {
                if (field != value)
                {
                    field?.PropertyChanged -= this.calculator_PropertyChanged;
                    field = value;
                    

                    if (field != null)
                    {
                        this.timer1.Interval = field.TimerResolution;

                        field.PropertyChanged += this.calculator_PropertyChanged;

                        this.txtOperand1.DataBindings.Add
                        (
                            nameof(TextBox.Text),
                            field,
                            nameof(Calculator.Operand1),
                            true,
                            DataSourceUpdateMode.OnPropertyChanged
                        );

                        this.txtOperand2.DataBindings.Add
                        (
                            nameof(TextBox.Text),
                            field,
                            nameof(Calculator.Operand2),
                            true,
                            DataSourceUpdateMode.OnPropertyChanged
                        );

                        this.resultBindingSource = new()
                        {
                            DataSource = this.TypedComponent
                        };
                        this.txtResult.DataBindings.Add
                        (
                            nameof(TextBox.Text),
                            this.resultBindingSource,
                            nameof(Calculator.Result),
                            true,
                            DataSourceUpdateMode.OnPropertyChanged
                        );

                        this.result2BindingSource = new()
                        {
                            DataSource = this.TypedComponent
                        };
                        this.txtResult2.DataBindings.Add
                        (
                            nameof(TextBox.Text),
                            this.result2BindingSource,
                            nameof(Calculator.Result2),
                            true,
                            DataSourceUpdateMode.OnPropertyChanged
                        );

                        frmCalculator.AddRadioCheckedBinding
                        (
                            this.rdoAdd,
                            field,
                            nameof(Calculator.Operation),
                            Calculator.OperationValue.Addition
                        );

                        frmCalculator.AddRadioCheckedBinding
                        (
                            this.rdoSubtract,
                            field,
                            nameof(Calculator.Operation),
                            Calculator.OperationValue.Subtraction
                        );

                        frmCalculator.AddRadioCheckedBinding
                        (
                            this.rdoMultiply,
                            field,
                            nameof(Calculator.Operation),
                            Calculator.OperationValue.Multiplication
                        );

                        frmCalculator.AddRadioCheckedBinding
                        (
                            this.rdoDivide,
                            field,
                            nameof(Calculator.Operation),
                            Calculator.OperationValue.Division
                        );
                    }
                }
            }
        }
    }
}


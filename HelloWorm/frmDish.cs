using System.ComponentModel.Design;
using WeifenLuo.WinFormsUI.Docking;

namespace ei8.Prototypes.HelloWorm
{
    public partial class frmDish : DockContent, IComponentForm<Dish>
    {
        private readonly DishPanel dishPanel;
        public frmDish(ISelectionService selectionService)
        {
            InitializeComponent();

            this.dishPanel = new DishPanel(selectionService)
            {
                Dish = null,
                Dock = DockStyle.Fill,
                Location = new Point(0, 0),
                Name = "dishPanel",
                Size = new Size(800, 450),
                TabIndex = 1
            };
            this.Controls.Add(dishPanel);
        }

        private void Dish_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var dish = (Dish)sender!;
            switch (e.PropertyName)
            { 
                case nameof(TypedComponent.TimerResolution):
                    this.timer1.Interval = dish.TimerResolution;
                    break;
                case nameof(TypedComponent.IsPlaying):
                    if (dish.IsPlaying)
                        this.timer1.Start();
                    else
                        this.timer1.Stop();
                    break;
            }
        }

        private void frmDish_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.TypedComponent = null;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (this.TypedComponent != null)
            {
                this.TypedComponent.ProcessTick();
                this.dishPanel.InvalidateDish();
            }
        }

        public object? Component => this.TypedComponent;

        public Dish? TypedComponent
        {
            get => this.dishPanel.Dish;
            set
            {
                if (this.dishPanel.Dish != value)
                {
                    if (this.dishPanel.Dish != null)
                    {
                        this.dishPanel.Dish.Stop();
                        this.dishPanel.Dish.PropertyChanged -= this.Dish_PropertyChanged;
                    }

                    this.dishPanel.Dish = value;

                    if (this.dishPanel.Dish != null)
                    {
                        this.timer1.Interval = this.dishPanel.Dish.TimerResolution;

                        this.dishPanel.Dish.PropertyChanged += this.Dish_PropertyChanged;
                    }

                    this.dishPanel.Invalidate();
                }
            }
        }
    }
}

using ei8.Cortex.Coding;
using ei8.Cortex.Coding.d23;
using ei8.Cortex.Coding.d23.Math.Arithmetic;
using ei8.Cortex.Coding.d23.Math.Comparison;
using ei8.Cortex.Coding.d23.Math.TruthTables;
using ei8.Cortex.Coding.Mirrors;
using ei8.Cortex.Coding.Model.Reflection;
using Microsoft.Extensions.DependencyInjection;
using NLog;
using System.ComponentModel;
using System.ComponentModel.Design;
using WeifenLuo.WinFormsUI.Docking;

namespace ei8.Prototypes.HelloWorm
{
    public partial class frmMain : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private readonly IServiceProvider serviceProvider;
        private readonly IProjectService projectService;
        private readonly ISelectionService selectionService;
        private readonly ISettingsService settingsService;

        public frmMain(IServiceProvider serviceProvider, IProjectService projectService, ISelectionService selectionService, ISettingsService settingsService)
        {
            InitializeComponent();

            this.dockPanel1.Theme = new VS2015LightTheme();
            this.dockPanel1.ActiveContentChanged += this.DockPanel1_ActiveContentChanged;
            this.serviceProvider = serviceProvider;
            this.projectService = projectService;
            this.projectService.ProjectChanging  += this.ProjectService_ProjectChanging;
            this.projectService.ProjectChanged += this.ProjectService_ProjectChanged;
            this.selectionService = selectionService;
            this.selectionService.SelectionChanging += this.SelectionService_SelectionChanging;
            this.selectionService.SelectionChanged += this.SelectionService_SelectionChanged;
            this.settingsService = settingsService;

            var pe = this.serviceProvider.GetRequiredService<frmProjectExplorer>();
            pe.DocumentActivationRequested += this.Pe_DocumentActivationRequested;

            this.mnuViewResetPeripherals_Click(this, EventArgs.Empty);
            this.ProjectService_ProjectChanged(this, EventArgs.Empty);
        }

        private void Pe_DocumentActivationRequested(object? sender, DocumentActivationRequestedEventArgs e)
        {
            if (e.Object is Dish dish)
            {
                var matchingDishForm = this.dockPanel1.Documents.SingleOrDefault(d => d is frmDish fd && fd.TypedComponent == dish);

                if (matchingDishForm != null)
                    matchingDishForm.DockHandler.Show();
                else
                    this.ShowComponent<Dish, frmDish>(dish);
            }
        }

        private void ProjectService_ProjectChanging(object? sender, EventArgs e)
        {
            if (this.dockPanel1.Panes.Any(p => p.DockState == DockState.Document))
            {
                // TODO: stop all dishes in current project (Dispose?)
                frmMain.logger.Info(new LogMessageGenerator(() => "Project changing, closing all document(s)..."));

                foreach (var p in this.dockPanel1.Panes.Where(p => p.DockState == DockState.Document).ToArray())
                    foreach (var d in p.Contents.ToArray())
                        d.DockHandler.Close();
            }
        }

        private void ProjectService_ProjectChanged(object? sender, EventArgs e)
        {
            var project = this.projectService.GetProject();

            this.mnuProject.Enabled = project != null;
        }

        private void DockPanel1_ActiveContentChanged(object? sender, EventArgs e)
        {
            if (this.dockPanel1.ActiveContent is IComponentForm cf)
                this.selectionService.SetSelectedComponents(new[] { cf.Component });
        }

        private void SelectionService_SelectionChanged(object? sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is Dish d)
                d.NotifyCollectionChanged += this.Dish_NotifyCollectionChanged;

            this.mnuViewCode.Enabled = this.selectionService.PrimarySelection is ISpikable;

            if (this.selectionService.PrimarySelection is INotifyPropertyChanged t)
            {
                if (t is ITemporal)
                {
                    t.PropertyChanged += this.Temporal_PropertyChanged;
                }
            }
            this.UpdateTemporalToolbar();
        }

        private void SelectionService_SelectionChanging(object? sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is Dish d)
                d.NotifyCollectionChanged -= this.Dish_NotifyCollectionChanged;

            if (this.selectionService.PrimarySelection is INotifyPropertyChanged t)
            {
                if (t is ITemporal)
                {
                    t.PropertyChanged -= this.Temporal_PropertyChanged;
                }
            }
            this.UpdateTemporalToolbar();
        }

        private void Temporal_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(Dish.CanPlay):
                case nameof(Dish.CanStop):
                case nameof(Dish.IsPlaying):
                    this.UpdateTemporalToolbar();
                    break;
            }
        }

        private void txtTimerResolution_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = !int.TryParse(this.txtTimerResolution.Text, out _);
        }

        private void txtTimerResolution_Validated(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is ITemporal t)
                t.TimerResolution = int.Parse(this.txtTimerResolution.Text);
        }

        private void UpdateTemporalToolbar()
        {
            if (this.selectionService.PrimarySelection is ITemporal t)
            {
                this.tsbTemporalPlay.Enabled = t.CanPlay;
                this.tsbTemporalStop.Enabled = t.CanStop;
                this.txtTimerResolution.Text = t.TimerResolution.ToString();
                this.txtTimerResolution.Enabled = true;
            }
            else
            {
                this.tsbTemporalPlay.Enabled =
                    this.tsbTemporalStop.Enabled =
                    false;
                this.txtTimerResolution.Text = string.Empty;
                this.txtTimerResolution.Enabled = false;
            }
        }

        private void UpdateObjectCount(Dish? dish)
        {
            if (dish != null)
                this.tslblCount.Text = $"Object(s): {dish.Components.Count()}";
        }

        private void Dish_NotifyCollectionChanged(object? sender, EventArgs e) => this.UpdateObjectCount((Dish?)sender);

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsbTemporalPlay_Click(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is ITemporal t)
                t.Play();
        }

        private void tsbTemporalStop_Click(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is ITemporal t)
                t.Stop();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.selectionService.SetSelectedComponents(null);
        }

        private async void mnuToolsInitializeAvatar_Click(object sender, EventArgs e)
        {
            string avatarUrl = InputBox.ShowDialog(this, "Avatar URL", "Enter Avatar URL", "http://fibona.cc/worm1/av8r/");

            if (
                this.settingsService.Mirrors != null &&
                this.settingsService.Mirrors.TryGetByKey(typeof(Worm).ToMethodKeyString(nameof(Worm.Rotate), typeof(Worm.RotationDirection), typeof(Worm.RotationDegrees)), out MirrorConfig? rotateConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDirection.Clockwise.ToKeyString(), out MirrorConfig? clockwiseConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDirection.CounterClockwise.ToKeyString(), out MirrorConfig? counterClockwiseConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDegrees.Small.ToKeyString(), out MirrorConfig? smallConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDegrees.Medium.ToKeyString(), out MirrorConfig? mediumConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDegrees.Large.ToKeyString(), out MirrorConfig? largeConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.RotationDegrees.ExtraLarge.ToKeyString(), out MirrorConfig? extraLargeConfig) &&
                this.settingsService.Mirrors.TryGetByKey(typeof(Odor).ToKeyString(), out MirrorConfig? odorConfig) &&
                this.settingsService.Mirrors.TryGetByKey(typeof(Dish).ToKeyString(), out MirrorConfig? dishConfig) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector1.ToKeyString(), out MirrorConfig? sector1Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector2.ToKeyString(), out MirrorConfig? sector2Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector3.ToKeyString(), out MirrorConfig? sector3Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector4.ToKeyString(), out MirrorConfig? sector4Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector5.ToKeyString(), out MirrorConfig? sector5Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector6.ToKeyString(), out MirrorConfig? sector6Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector7.ToKeyString(), out MirrorConfig? sector7Config) &&
                this.settingsService.Mirrors.TryGetByKey(Worm.SectorValues.Sector8.ToKeyString(), out MirrorConfig? sector8Config)
            )
            {
                // ... Output neurons
                var rotateNeuron = NetworkHelper.CreateNeuron(rotateConfig);
                var clockwiseNeuron = NetworkHelper.CreateNeuron(clockwiseConfig);
                var counterClockwiseNeuron = NetworkHelper.CreateNeuron(counterClockwiseConfig);
                var smallNeuron = NetworkHelper.CreateNeuron(smallConfig);
                var mediumNeuron = NetworkHelper.CreateNeuron(mediumConfig);
                var largeNeuron = NetworkHelper.CreateNeuron(largeConfig);
                var extraLargeNeuron = NetworkHelper.CreateNeuron(extraLargeConfig);

                // ... Interneurons
                var dishSector1Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, mediumNeuron);
                var dishSector2Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, smallNeuron);
                var dishSector7Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, smallNeuron);
                var dishSector8Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, mediumNeuron);

                var odorSector1Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, smallNeuron);
                var odorSector2Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, mediumNeuron);
                var odorSector3Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, largeNeuron);
                var odorSector4Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, clockwiseNeuron, extraLargeNeuron);
                var odorSector5Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, extraLargeNeuron);
                var odorSector6Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, largeNeuron);
                var odorSector7Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, mediumNeuron);
                var odorSector8Neuron = NetworkHelper.CreateInterneuronNetworkByOutputNeurons(rotateNeuron, counterClockwiseNeuron, smallNeuron);

                // ... Input Neurons
                IEnumerable<ReadOnlyNetwork> inputNeuronNetworks = [
                    NetworkHelper.CreateInputNeuronNetwork(
                        odorConfig,
                        0.5f,
                        odorSector1Neuron,
                        odorSector2Neuron,
                        odorSector3Neuron,
                        odorSector4Neuron,
                        odorSector5Neuron,
                        odorSector6Neuron,
                        odorSector7Neuron,
                        odorSector8Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        dishConfig,
                        0.5f,
                        dishSector1Neuron,
                        dishSector2Neuron,
                        dishSector7Neuron,
                        dishSector8Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector1Config,
                        0.5f,
                        odorSector1Neuron,
                        dishSector1Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector2Config,
                        0.5f,
                        odorSector2Neuron,
                        dishSector2Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector3Config,
                        0.5f,
                        odorSector3Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector4Config,
                        0.5f,
                        odorSector4Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector5Config,
                        0.5f,
                        odorSector5Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector6Config,
                        0.5f,
                        odorSector6Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector7Config,
                        0.5f,
                        odorSector7Neuron,
                        dishSector7Neuron
                    ),
                    NetworkHelper.CreateInputNeuronNetwork(
                        sector8Config,
                        0.5f,
                        odorSector8Neuron,
                        dishSector8Neuron
                    )
                ];

                var ns = new Network();
                ns.AddReplaceItems(
                    [
                        rotateNeuron,
                        clockwiseNeuron,
                        counterClockwiseNeuron,
                        smallNeuron,
                        mediumNeuron,
                        largeNeuron,
                        extraLargeNeuron
                    ]
                );
                ns.AddReplaceItems(
                    [
                        dishSector1Neuron,
                        dishSector2Neuron,
                        dishSector7Neuron,
                        dishSector8Neuron,
                        odorSector1Neuron,
                        odorSector2Neuron,
                        odorSector3Neuron,
                        odorSector4Neuron,
                        odorSector5Neuron,
                        odorSector6Neuron,
                        odorSector7Neuron,
                        odorSector8Neuron,
                        .. inputNeuronNetworks
                    ]
                );

                // HACK: use to add worm without need for an Avatar
                var matchingDishForm = this.dockPanel1.Documents.SingleOrDefault(d => d is frmDish);
                if (matchingDishForm is frmDish fd && fd.TypedComponent != null)
                {
                    var newWorm = this.serviceProvider.GetRequiredService<Worm>();
                    newWorm.Initialize(
                        ExtensionMethods.CreateUnusedName(
                            (i) => $"{nameof(Worm)}{i.ToString()}",
                            (s) => fd.TypedComponent.Components.OfType<INamed>().Any(dcn => dcn.Name == s)
                        ),
                        fd.TypedComponent
                    );
                    newWorm.Load(ns);
                    newWorm.Initialize(this.settingsService.Mirrors);
                    fd.TypedComponent.Add(newWorm);
                }

                // Create neurons
                // HACK: var rp = new RequestProvider();
                //rp.SetHttpClientHandler(new HttpClientHandler());
                //var neuronClient = new HttpNeuronClient(rp);

                //foreach (var n in ns.GetItems<Neuron>())
                //    await neuronClient.CreateNeuron(
                //        avatarUrl,
                //        n.Id.ToString(),
                //        n.Tag,
                //        null,
                //        n.MirrorUrl,
                //        "bearerToken"
                //    );

                //var terminalClient = new HttpTerminalClient(rp);
                //foreach (var t in ns.GetItems<Terminal>())
                //    await terminalClient.CreateTerminal(
                //        avatarUrl,
                //        t.Id.ToString(),
                //        t.PresynapticNeuronId.ToString(),
                //        t.PostsynapticNeuronId.ToString(),
                //        Enum.Parse<neurUL.Cortex.Common.NeurotransmitterEffect>(t.Effect.ToString()),
                //        t.Strength,
                //        null,
                //        "bearerToken"
                //    );
            }
        }

        private void mnuProjectSettings_Click(object sender, EventArgs e)
        {
            this.selectionService.SetSelectedComponents(new[] { this.settingsService });
        }

        private void mnuProjectAddDish_Click(object sender, EventArgs e)
        {
            var newDish = serviceProvider.GetRequiredService<Dish>();
            this.ShowComponent<Dish, frmDish>(newDish);

            var project = this.projectService.GetProject();
            ArgumentNullException.ThrowIfNull(project);
            project.Add(newDish);
        }

        private void mnuFileNewProject_Click(object sender, EventArgs e)
        {
            this.projectService.SetProject(
                this.serviceProvider.GetRequiredService<Project>()
            );

            frmMain.logger.Info(new LogMessageGenerator(() => "New Project created."));
        }

        private void mnuViewResetPeripherals_Click(object sender, EventArgs e)
        {
            this.mnuViewProperties_Click(sender, EventArgs.Empty);

            this.mnuViewToolbox_Click(this, EventArgs.Empty);

            this.mnuViewOutput_Click(this, EventArgs.Empty);

            this.mnuViewProjectExplorer_Click(this, EventArgs.Empty);
        }

        private void mnuViewCodeGraph_Click(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is ISpikable)
            {
                var fc = this.serviceProvider.GetRequiredService<frmGraph>();
                fc.Show(this.dockPanel1, DockState.Document);
            }
        }

        private void mnuTimePlay_Click(object sender, EventArgs e)
        {
            this.tsbTemporalPlay_Click(sender, EventArgs.Empty);
        }

        private void mnuTimePause_Click(object sender, EventArgs e)
        {
            this.tsbTemporalStop_Click(sender, EventArgs.Empty);
        }

        private void mnuViewToolbox_Click(object sender, EventArgs e)
        {
            var tb = this.serviceProvider.GetRequiredService<frmToolbox>();
            tb.Show(this.dockPanel1, DockState.DockLeftAutoHide);
            tb.Pane.Show();
            tb.Activate();
        }

        private void mnuViewProjectExplorer_Click(object sender, EventArgs e)
        {
            var pe = this.serviceProvider.GetRequiredService<frmProjectExplorer>();
            pe.Show(this.dockPanel1.Panes[0], DockAlignment.Top, 0.50);
        }

        private void mnuViewProperties_Click(object sender, EventArgs e)
        {
            var fp = this.serviceProvider.GetRequiredService<frmProperties>();
            fp.Show(this.dockPanel1, DockState.DockRight);
        }

        private void mnuViewOutput_Click(object sender, EventArgs e)
        {
            var o = this.serviceProvider.GetRequiredService<frmOutput>();
            o.Show(this.dockPanel1, DockState.DockBottom);
        }

        private void mnuViewCodeTree_Click(object sender, EventArgs e)
        {
            var fc = this.serviceProvider.GetRequiredService<frmTree>();
            fc.Show(this.dockPanel1, DockState.Document);
        }

        private void mnuWindowNewHorizontal_Click(object sender, EventArgs e)
        {
            if (this.dockPanel1.ActiveContent?.DockHandler.Pane.Contents.Count() > 1)
                this.dockPanel1.ActiveContent.DockHandler.Show(this.dockPanel1.ActiveContent.DockHandler.Pane, DockAlignment.Bottom, 0.5);
        }

        private void mnuWindowNewVertical_Click(object sender, EventArgs e)
        {
            if (this.dockPanel1.ActiveContent?.DockHandler.Pane.Contents.Count() > 1)
                this.dockPanel1.ActiveContent.DockHandler.Show(this.dockPanel1.ActiveContent.DockHandler.Pane, DockAlignment.Right, 0.5);
        }

        private void mnuWindowMoveToNextDocumentGroup_Click(object sender, EventArgs e)
        {
            frmMain.MoveToDocumentGroup(
                this.dockPanel1.ActiveContent.DockHandler,
                (currentIndex, documentPanes) =>
                    currentIndex < documentPanes.Count() - 1 ?
                        currentIndex + 1 :
                        0
            );
        }

        private void mnuWindowMoveToPreviousDocumentGroup_Click(object sender, EventArgs e)
        {
            frmMain.MoveToDocumentGroup(
                this.dockPanel1.ActiveContent.DockHandler,
                (currentIndex, documentPanes) =>
                    currentIndex > 0 ?
                        currentIndex - 1 :
                        documentPanes.Count() - 1
            );
        }

        private static void MoveToDocumentGroup(
            DockContentHandler handler,
            Func<int, IEnumerable<DockPane>, int> newIndexRetriever
        )
        {
            if (handler.DockState == DockState.Document)
            {
                var documentPanes = handler.DockPanel.Panes
                    .Where(p => p.DockState == DockState.Document)
                    .GroupBy(p => p.Top)
                    .OrderBy(tg => tg.Key)
                    .SelectMany(g => g.OrderBy(p => p.Left));

                if (documentPanes.Any() && documentPanes.Count() > 1)
                {
                    var currentIndex = Array.IndexOf(
                        documentPanes.ToArray(),
                        handler.Pane
                    );

                    var newIndex = newIndexRetriever(currentIndex, documentPanes);
                    var newPane = documentPanes.ElementAt(newIndex);
                    handler.Show(
                        newPane,
                        newPane.Contents.First()
                    );
                }
            }
        }

        private void mnuWindowCloseDocumentTab_Click(object sender, EventArgs e)
        {
            if (this.dockPanel1.ActiveContent?.DockHandler.DockState == DockState.Document)
                this.dockPanel1.ActiveContent.DockHandler.Close();
        }

        private void aboutHelloWormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Hello Worm v{Application.ProductVersion.Split('+').First()}");
        }

        private void mnuProjectAddCalculator_Click(object sender, EventArgs e)
        {
            var newCalculator = serviceProvider.GetRequiredService<Calculator>();
            this.ShowComponent<Calculator, frmCalculator>(newCalculator);

            var sheet = this.serviceProvider.GetRequiredService<Worksheet>();
            sheet.Load(frmMain.CreateCalculator());
            sheet.Initialize($"{nameof(Worksheet)} - Calculator", newCalculator);
            newCalculator.Add(sheet);
            var project = this.projectService.GetProject();
            ArgumentNullException.ThrowIfNull(project);
            project.Add(newCalculator);
        }

        private void ShowComponent<TComp, TForm>(TComp component)
            where TForm : notnull, DockContent, IComponentForm<TComp>
            where TComp : IComponent, INamed
        {
            var form =
                this.dockPanel1.Contents.OfType<TForm>().SingleOrDefault(dc => dc.Text == component.Name);

            if (form == null)
            {
                form = this.serviceProvider.GetRequiredService<TForm>();
                form.TypedComponent = component;
                component.PropertyChanged += (s, e) =>
                {
                    switch (e.PropertyName)
                    {
                        case nameof(INamed.Name):
                            form.Text = component.Name;
                            break;
                    }
                };
                if (string.IsNullOrEmpty(component.Name))
                    component.Name =
                        ExtensionMethods.CreateUnusedName
                        (
                            (i) => $"{typeof(TComp).Name}{i}",
                            (s) => this.dockPanel1.Contents.OfType<TForm>().Any(fd => fd.TypedComponent?.Name == s)
                        );
            }
            form.Show(this.dockPanel1, DockState.Document);
        }

        private static ReadOnlyNetwork CreateCalculator()
        {
            Network net = new();

            string comparatorPrefix = nameof(Comparator) + 1;
            string subtractorPrefix = nameof(Subtractor) + 1;
            string adderPrefix = nameof(Adder) + 1;
            if
            (
            #region Adder
                BinaryNeuronParameter.TryCreate(out var precedingCarryOver, adderPrefix) &&
                Adder.TryCreate
                (
                    out var adder,
                    Adder.CreateDefaultParameters
                    (
                        precedingCarryOver,
                        0
                    ),
                    new(),
                    parameterExpression: adderPrefix
                ) &&
            #endregion
            #region Subtractor
                BinaryNeuronParameter.TryCreate(out var precedingBorrow, subtractorPrefix) &&
                Subtractor.TryCreate
                (
                    out var subtractor,
                    Subtractor.CreateDefaultParameters
                    (
                        precedingBorrow,
                        0
                    ),
                    new(),
                    parameterExpression: subtractorPrefix
                ) &&
            #endregion
            #region Multiplier
                Multiplier.TryCreate
                (
                    out var multiplier,
                    Multiplier.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Multiplier) + 1
                ) &&
                DynamicMultiplier.TryCreate
                (
                    out var dynamicMultiplier, //
                    multiplier,
                    adder,
                    nameof(DynamicMultiplier) + 1
                ) &&
            #endregion
            #region Divider
                Divider.TryCreate
                (
                    out var divider,
                    Divider.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Divider) + 1
                ) &&
                BinaryNeuronParameter.TryCreate(out var comparand1, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var comparand2, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var areEqual, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isLessThan, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isGreaterThan, comparatorPrefix) &&
                Comparator.TryCreate
                (
                    out var COMPARATOR___Comparand1__Comparand2,
                    new(new(comparand1, comparand2), new(areEqual, isLessThan, isGreaterThan)),
                    new(InterneuronTagInfo.CreateByCommonTagPrefix(comparatorPrefix, 2))
                ) &&
                DynamicDivider.TryCreate
                (
                    out var dynamicDivider, //
                    divider,
                    COMPARATOR___Comparand1__Comparand2,
                    multiplier,
                    subtractor,
                    nameof(DynamicDivider) + 1
                )
            #endregion
            )
            {
                net.AddReplaceItems
                (
                    dynamicMultiplier,
                    dynamicDivider
                );
            }

            return net;
        }
    }
}

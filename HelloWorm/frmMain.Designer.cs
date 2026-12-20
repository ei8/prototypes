namespace ei8.Prototypes.HelloWorm
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.dockPanel1 = new WeifenLuo.WinFormsUI.Docking.DockPanel();
            this.statusStrip1 = new StatusStrip();
            this.tslblStatus = new ToolStripStatusLabel();
            this.tslblCount = new ToolStripStatusLabel();
            this.toolStripContainer1 = new ToolStripContainer();
            this.menuStrip1 = new MenuStrip();
            this.toolStripMenuItem3 = new ToolStripMenuItem();
            this.mnuFileNewProject = new ToolStripMenuItem();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.exitToolStripMenuItem = new ToolStripMenuItem();
            this.mnuView = new ToolStripMenuItem();
            this.mnuViewCode = new ToolStripMenuItem();
            this.mnuViewCodeGraph = new ToolStripMenuItem();
            this.mnuViewCodeTree = new ToolStripMenuItem();
            this.toolStripSeparator3 = new ToolStripSeparator();
            this.mnuViewToolbox = new ToolStripMenuItem();
            this.mnuViewProjectExplorer = new ToolStripMenuItem();
            this.mnuViewProperties = new ToolStripMenuItem();
            this.mnuViewOutput = new ToolStripMenuItem();
            this.toolStripSeparator4 = new ToolStripSeparator();
            this.mnuViewResetPeripherals = new ToolStripMenuItem();
            this.mnuProject = new ToolStripMenuItem();
            this.mnuProjectAddDish = new ToolStripMenuItem();
            this.mnuProjectAddCalculator = new ToolStripMenuItem();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.mnuProjectSettings = new ToolStripMenuItem();
            this.toolStripMenuItem2 = new ToolStripMenuItem();
            this.mnuTimePlay = new ToolStripMenuItem();
            this.mnuTimePause = new ToolStripMenuItem();
            this.toolStripMenuItem1 = new ToolStripMenuItem();
            this.mnuToolsInitializeAvatar = new ToolStripMenuItem();
            this.toolStripMenuItem4 = new ToolStripMenuItem();
            this.mnuWindowNewHorizontal = new ToolStripMenuItem();
            this.mnuWindowNewVertical = new ToolStripMenuItem();
            this.mnuWindowMoveToNextDocumentGroup = new ToolStripMenuItem();
            this.mnuWindowMoveToPreviousDocumentGroup = new ToolStripMenuItem();
            this.mnuWindowCloseDocumentTab = new ToolStripMenuItem();
            this.helpToolStripMenuItem = new ToolStripMenuItem();
            this.aboutHelloWormToolStripMenuItem = new ToolStripMenuItem();
            this.tsTemporal = new ToolStrip();
            this.txtTimerResolution = new ToolStripTextBox();
            this.tsbTemporalPlay = new ToolStripButton();
            this.tsbTemporalStop = new ToolStripButton();
            this.statusStrip1.SuspendLayout();
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.TopToolStripPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.tsTemporal.SuspendLayout();
            this.SuspendLayout();
            // 
            // dockPanel1
            // 
            this.dockPanel1.Dock = DockStyle.Fill;
            this.dockPanel1.Location = new Point(0, 0);
            this.dockPanel1.Name = "dockPanel1";
            this.dockPanel1.Size = new Size(800, 379);
            this.dockPanel1.TabIndex = 7;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new ToolStripItem[] { this.tslblStatus, this.tslblCount });
            this.statusStrip1.Location = new Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new Size(800, 22);
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tslblStatus
            // 
            this.tslblStatus.Name = "tslblStatus";
            this.tslblStatus.Size = new Size(785, 17);
            this.tslblStatus.Spring = true;
            // 
            // tslblCount
            // 
            this.tslblCount.Name = "tslblCount";
            this.tslblCount.Size = new Size(0, 17);
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.dockPanel1);
            this.toolStripContainer1.ContentPanel.Size = new Size(800, 379);
            this.toolStripContainer1.Dock = DockStyle.Fill;
            this.toolStripContainer1.Location = new Point(0, 0);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.Size = new Size(800, 428);
            this.toolStripContainer1.TabIndex = 10;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.menuStrip1);
            this.toolStripContainer1.TopToolStripPanel.Controls.Add(this.tsTemporal);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = DockStyle.None;
            this.menuStrip1.Items.AddRange(new ToolStripItem[] { this.toolStripMenuItem3, this.mnuView, this.mnuProject, this.toolStripMenuItem2, this.toolStripMenuItem1, this.toolStripMenuItem4, this.helpToolStripMenuItem });
            this.menuStrip1.Location = new Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new Size(800, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { this.mnuFileNewProject, this.toolStripSeparator2, this.exitToolStripMenuItem });
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new Size(37, 20);
            this.toolStripMenuItem3.Text = "&File";
            // 
            // mnuFileNewProject
            // 
            this.mnuFileNewProject.Image = (Image)resources.GetObject("mnuFileNewProject.Image");
            this.mnuFileNewProject.Name = "mnuFileNewProject";
            this.mnuFileNewProject.ShortcutKeys = Keys.Control | Keys.N;
            this.mnuFileNewProject.Size = new Size(181, 22);
            this.mnuFileNewProject.Text = "New &Project";
            this.mnuFileNewProject.Click += this.mnuFileNewProject_Click;
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new Size(178, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            this.exitToolStripMenuItem.Size = new Size(181, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += this.exitToolStripMenuItem_Click;
            // 
            // mnuView
            // 
            this.mnuView.DropDownItems.AddRange(new ToolStripItem[] { this.mnuViewCode, this.toolStripSeparator3, this.mnuViewToolbox, this.mnuViewProjectExplorer, this.mnuViewProperties, this.mnuViewOutput, this.toolStripSeparator4, this.mnuViewResetPeripherals });
            this.mnuView.Name = "mnuView";
            this.mnuView.Size = new Size(44, 20);
            this.mnuView.Text = "&View";
            // 
            // mnuViewCode
            // 
            this.mnuViewCode.DropDownItems.AddRange(new ToolStripItem[] { this.mnuViewCodeGraph, this.mnuViewCodeTree });
            this.mnuViewCode.Enabled = false;
            this.mnuViewCode.Name = "mnuViewCode";
            this.mnuViewCode.Size = new Size(174, 22);
            this.mnuViewCode.Text = "&Code";
            // 
            // mnuViewCodeGraph
            // 
            this.mnuViewCodeGraph.Name = "mnuViewCodeGraph";
            this.mnuViewCodeGraph.ShortcutKeys = Keys.Shift | Keys.F7;
            this.mnuViewCodeGraph.Size = new Size(157, 22);
            this.mnuViewCodeGraph.Text = "Graph";
            this.mnuViewCodeGraph.Click += this.mnuViewCodeGraph_Click;
            // 
            // mnuViewCodeTree
            // 
            this.mnuViewCodeTree.Name = "mnuViewCodeTree";
            this.mnuViewCodeTree.ShortcutKeys = Keys.F7;
            this.mnuViewCodeTree.Size = new Size(157, 22);
            this.mnuViewCodeTree.Text = "&Tree";
            this.mnuViewCodeTree.Click += this.mnuViewCodeTree_Click;
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new Size(171, 6);
            // 
            // mnuViewToolbox
            // 
            this.mnuViewToolbox.Name = "mnuViewToolbox";
            this.mnuViewToolbox.Size = new Size(174, 22);
            this.mnuViewToolbox.Text = "&Toolbox";
            this.mnuViewToolbox.Click += this.mnuViewToolbox_Click;
            // 
            // mnuViewProjectExplorer
            // 
            this.mnuViewProjectExplorer.Name = "mnuViewProjectExplorer";
            this.mnuViewProjectExplorer.Size = new Size(174, 22);
            this.mnuViewProjectExplorer.Text = "&Project Explorer";
            this.mnuViewProjectExplorer.Click += this.mnuViewProjectExplorer_Click;
            // 
            // mnuViewProperties
            // 
            this.mnuViewProperties.Name = "mnuViewProperties";
            this.mnuViewProperties.Size = new Size(174, 22);
            this.mnuViewProperties.Text = "Properties &Window";
            this.mnuViewProperties.Click += this.mnuViewProperties_Click;
            // 
            // mnuViewOutput
            // 
            this.mnuViewOutput.Name = "mnuViewOutput";
            this.mnuViewOutput.Size = new Size(174, 22);
            this.mnuViewOutput.Text = "&Output";
            this.mnuViewOutput.Click += this.mnuViewOutput_Click;
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new Size(171, 6);
            // 
            // mnuViewResetPeripherals
            // 
            this.mnuViewResetPeripherals.Name = "mnuViewResetPeripherals";
            this.mnuViewResetPeripherals.Size = new Size(174, 22);
            this.mnuViewResetPeripherals.Text = "&Reset Peripherals";
            this.mnuViewResetPeripherals.Click += this.mnuViewResetPeripherals_Click;
            // 
            // mnuProject
            // 
            this.mnuProject.DropDownItems.AddRange(new ToolStripItem[] { this.mnuProjectAddDish, this.mnuProjectAddCalculator, this.toolStripSeparator1, this.mnuProjectSettings });
            this.mnuProject.Name = "mnuProject";
            this.mnuProject.Size = new Size(56, 20);
            this.mnuProject.Text = "&Project";
            // 
            // mnuProjectAddDish
            // 
            this.mnuProjectAddDish.Image = (Image)resources.GetObject("mnuProjectAddDish.Image");
            this.mnuProjectAddDish.Name = "mnuProjectAddDish";
            this.mnuProjectAddDish.Size = new Size(153, 22);
            this.mnuProjectAddDish.Text = "Add &Dish";
            this.mnuProjectAddDish.Click += this.mnuProjectAddDish_Click;
            // 
            // mnuProjectAddCalculator
            // 
            this.mnuProjectAddCalculator.Image = (Image)resources.GetObject("mnuProjectAddCalculator.Image");
            this.mnuProjectAddCalculator.Name = "mnuProjectAddCalculator";
            this.mnuProjectAddCalculator.Size = new Size(153, 22);
            this.mnuProjectAddCalculator.Text = "Add &Calculator";
            this.mnuProjectAddCalculator.Click += this.mnuProjectAddCalculator_Click;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(150, 6);
            // 
            // mnuProjectSettings
            // 
            this.mnuProjectSettings.Name = "mnuProjectSettings";
            this.mnuProjectSettings.Size = new Size(153, 22);
            this.mnuProjectSettings.Text = "&Settings";
            this.mnuProjectSettings.Click += this.mnuProjectSettings_Click;
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { this.mnuTimePlay, this.mnuTimePause });
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new Size(45, 20);
            this.toolStripMenuItem2.Text = "&Time";
            // 
            // mnuTimePlay
            // 
            this.mnuTimePlay.Image = (Image)resources.GetObject("mnuTimePlay.Image");
            this.mnuTimePlay.Name = "mnuTimePlay";
            this.mnuTimePlay.ShortcutKeys = Keys.F5;
            this.mnuTimePlay.Size = new Size(151, 22);
            this.mnuTimePlay.Text = "Play";
            this.mnuTimePlay.Click += this.mnuTimePlay_Click;
            // 
            // mnuTimePause
            // 
            this.mnuTimePause.Image = (Image)resources.GetObject("mnuTimePause.Image");
            this.mnuTimePause.Name = "mnuTimePause";
            this.mnuTimePause.ShortcutKeys = Keys.Control | Keys.F5;
            this.mnuTimePause.Size = new Size(151, 22);
            this.mnuTimePause.Text = "Pause";
            this.mnuTimePause.Click += this.mnuTimePause_Click;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { this.mnuToolsInitializeAvatar });
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new Size(46, 20);
            this.toolStripMenuItem1.Text = "&Tools";
            // 
            // mnuToolsInitializeAvatar
            // 
            this.mnuToolsInitializeAvatar.Name = "mnuToolsInitializeAvatar";
            this.mnuToolsInitializeAvatar.Size = new Size(163, 22);
            this.mnuToolsInitializeAvatar.Text = "&Initialize Avatar...";
            this.mnuToolsInitializeAvatar.Click += this.mnuToolsInitializeAvatar_Click;
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.DropDownItems.AddRange(new ToolStripItem[] { this.mnuWindowNewHorizontal, this.mnuWindowNewVertical, this.mnuWindowMoveToNextDocumentGroup, this.mnuWindowMoveToPreviousDocumentGroup, this.mnuWindowCloseDocumentTab });
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new Size(63, 20);
            this.toolStripMenuItem4.Text = "&Window";
            // 
            // mnuWindowNewHorizontal
            // 
            this.mnuWindowNewHorizontal.Name = "mnuWindowNewHorizontal";
            this.mnuWindowNewHorizontal.Size = new Size(261, 22);
            this.mnuWindowNewHorizontal.Text = "New &Horizontal Document Group";
            this.mnuWindowNewHorizontal.Click += this.mnuWindowNewHorizontal_Click;
            // 
            // mnuWindowNewVertical
            // 
            this.mnuWindowNewVertical.Name = "mnuWindowNewVertical";
            this.mnuWindowNewVertical.Size = new Size(261, 22);
            this.mnuWindowNewVertical.Text = "New &Vertical Document Group";
            this.mnuWindowNewVertical.Click += this.mnuWindowNewVertical_Click;
            // 
            // mnuWindowMoveToNextDocumentGroup
            // 
            this.mnuWindowMoveToNextDocumentGroup.Name = "mnuWindowMoveToNextDocumentGroup";
            this.mnuWindowMoveToNextDocumentGroup.Size = new Size(261, 22);
            this.mnuWindowMoveToNextDocumentGroup.Text = "Move to Ne&xt Document Group";
            this.mnuWindowMoveToNextDocumentGroup.Click += this.mnuWindowMoveToNextDocumentGroup_Click;
            // 
            // mnuWindowMoveToPreviousDocumentGroup
            // 
            this.mnuWindowMoveToPreviousDocumentGroup.Name = "mnuWindowMoveToPreviousDocumentGroup";
            this.mnuWindowMoveToPreviousDocumentGroup.Size = new Size(261, 22);
            this.mnuWindowMoveToPreviousDocumentGroup.Text = "Move to P&revious Document Group";
            this.mnuWindowMoveToPreviousDocumentGroup.Click += this.mnuWindowMoveToPreviousDocumentGroup_Click;
            // 
            // mnuWindowCloseDocumentTab
            // 
            this.mnuWindowCloseDocumentTab.Name = "mnuWindowCloseDocumentTab";
            this.mnuWindowCloseDocumentTab.Size = new Size(261, 22);
            this.mnuWindowCloseDocumentTab.Text = "Close &Document Tab";
            this.mnuWindowCloseDocumentTab.Click += this.mnuWindowCloseDocumentTab_Click;
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { this.aboutHelloWormToolStripMenuItem });
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutHelloWormToolStripMenuItem
            // 
            this.aboutHelloWormToolStripMenuItem.Name = "aboutHelloWormToolStripMenuItem";
            this.aboutHelloWormToolStripMenuItem.Size = new Size(174, 22);
            this.aboutHelloWormToolStripMenuItem.Text = "&About Hello Worm";
            this.aboutHelloWormToolStripMenuItem.Click += this.aboutHelloWormToolStripMenuItem_Click;
            // 
            // tsTemporal
            // 
            this.tsTemporal.Dock = DockStyle.None;
            this.tsTemporal.Items.AddRange(new ToolStripItem[] { this.txtTimerResolution, this.tsbTemporalPlay, this.tsbTemporalStop });
            this.tsTemporal.Location = new Point(3, 24);
            this.tsTemporal.Name = "tsTemporal";
            this.tsTemporal.Size = new Size(191, 25);
            this.tsTemporal.TabIndex = 7;
            // 
            // txtTimerResolution
            // 
            this.txtTimerResolution.MaxLength = 4;
            this.txtTimerResolution.Name = "txtTimerResolution";
            this.txtTimerResolution.Size = new Size(100, 25);
            this.txtTimerResolution.TextBoxTextAlign = HorizontalAlignment.Right;
            this.txtTimerResolution.Validating += this.txtTimerResolution_Validating;
            this.txtTimerResolution.Validated += this.txtTimerResolution_Validated;
            // 
            // tsbTemporalPlay
            // 
            this.tsbTemporalPlay.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbTemporalPlay.Image = (Image)resources.GetObject("tsbTemporalPlay.Image");
            this.tsbTemporalPlay.ImageTransparentColor = Color.Magenta;
            this.tsbTemporalPlay.Name = "tsbTemporalPlay";
            this.tsbTemporalPlay.Size = new Size(23, 22);
            this.tsbTemporalPlay.Text = "Play";
            this.tsbTemporalPlay.Click += this.tsbTemporalPlay_Click;
            // 
            // tsbTemporalStop
            // 
            this.tsbTemporalStop.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbTemporalStop.Image = (Image)resources.GetObject("tsbTemporalStop.Image");
            this.tsbTemporalStop.ImageTransparentColor = Color.Magenta;
            this.tsbTemporalStop.Name = "tsbTemporalStop";
            this.tsbTemporalStop.Size = new Size(23, 22);
            this.tsbTemporalStop.Text = "toolStripButton1";
            this.tsbTemporalStop.ToolTipText = "Pause";
            this.tsbTemporalStop.Click += this.tsbTemporalStop_Click;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.toolStripContainer1);
            this.Controls.Add(this.statusStrip1);
            this.Icon = (Icon)resources.GetObject("$this.Icon");
            this.IsMdiContainer = true;
            this.Name = "frmMain";
            this.Text = "Hello Worm - ei8.io";
            this.WindowState = FormWindowState.Maximized;
            this.Load += this.frmMain_Load;
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            this.toolStripContainer1.TopToolStripPanel.PerformLayout();
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tsTemporal.ResumeLayout(false);
            this.tsTemporal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private WeifenLuo.WinFormsUI.Docking.DockPanel dockPanel1;
        private StatusStrip statusStrip1;
        private ToolStripContainer toolStripContainer1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mnuToolsInitializeAvatar;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutHelloWormToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripStatusLabel tslblStatus;
        private ToolStripStatusLabel tslblCount;
        private ToolStrip tsTemporal;
        private ToolStripButton tsbTemporalPlay;
        private ToolStripButton tsbTemporalStop;
        private ToolStripMenuItem mnuProject;
        private ToolStripMenuItem mnuProjectSettings;
        private ToolStripMenuItem mnuProjectAddDish;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuFileNewProject;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuViewResetPeripherals;
        private ToolStripMenuItem mnuViewCode;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem mnuTimePlay;
        private ToolStripMenuItem mnuTimePause;
        private ToolStripMenuItem mnuViewToolbox;
        private ToolStripMenuItem mnuViewProjectExplorer;
        private ToolStripMenuItem mnuViewProperties;
        private ToolStripMenuItem mnuViewOutput;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem mnuViewCodeGraph;
        private ToolStripMenuItem mnuViewCodeTree;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem mnuWindowNewHorizontal;
        private ToolStripMenuItem mnuWindowNewVertical;
        private ToolStripMenuItem mnuWindowMoveToNextDocumentGroup;
        private ToolStripMenuItem mnuWindowMoveToPreviousDocumentGroup;
        private ToolStripMenuItem mnuWindowCloseDocumentTab;
        private ToolStripMenuItem mnuProjectAddCalculator;
        private ToolStripTextBox txtTimerResolution;
    }
}
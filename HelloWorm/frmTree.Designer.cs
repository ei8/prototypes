namespace ei8.Prototypes.HelloWorm
{
    partial class frmTree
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTree));
            this.listView1 = new ListView();
            this.columnHeader2 = new ColumnHeader();
            this.columnHeader1 = new ColumnHeader();
            this.toolStrip1 = new ToolStrip();
            this.tsbReload = new ToolStripButton();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.tsbSpike = new ToolStripButton();
            this.toolStripSeparator4 = new ToolStripSeparator();
            this.tsbStartProcess = new ToolStripDropDownButton();
            this.mnuStartProcessDoUntil = new ToolStripMenuItem();
            this.mnuStartProcessAddition = new ToolStripMenuItem();
            this.sequentialToolStripMenuItem = new ToolStripMenuItem();
            this.dynamicToolStripMenuItem = new ToolStripMenuItem();
            this.subtractionToolStripMenuItem = new ToolStripMenuItem();
            this.mnuSubtractionDynamic = new ToolStripMenuItem();
            this.toolStripMenuItem2 = new ToolStripMenuItem();
            this.dynamicMultiplicationToolStripMenuItem = new ToolStripMenuItem();
            this.toolStripMenuItem3 = new ToolStripMenuItem();
            this.comparatorToolStripMenuItem = new ToolStripMenuItem();
            this.toolStripMenuItem4 = new ToolStripMenuItem();
            this.dynamicDivisionToolStripMenuItem1 = new ToolStripMenuItem();
            this.toolStripMenuItem1 = new ToolStripSeparator();
            this.setTimerIntervalToolStripMenuItem = new ToolStripMenuItem();
            this.tsbStopProcess = new ToolStripButton();
            this.toolStripSeparator3 = new ToolStripSeparator();
            this.tsbCheckAll = new ToolStripButton();
            this.tsbCheckSelected = new ToolStripButton();
            this.tstbFilter = new ToolStripTextBox();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.tsbFocusChecked = new ToolStripButton();
            this.tsbFocusReflexArc = new ToolStripButton();
            this.tsbHideSelectedTags = new ToolStripDropDownButton();
            this.hideSelectedTagsToolStripMenuItem = new ToolStripMenuItem();
            this.mnuHideLogicGatesInterneuronsTags = new ToolStripMenuItem();
            this.tsbCopyIds = new ToolStripButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.CheckBoxes = true;
            this.listView1.Columns.AddRange(new ColumnHeader[] { this.columnHeader2, this.columnHeader1 });
            this.listView1.Dock = DockStyle.Fill;
            this.listView1.FullRowSelect = true;
            this.listView1.Location = new Point(0, 25);
            this.listView1.Name = "listView1";
            this.listView1.Size = new Size(800, 425);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = View.Details;
            this.listView1.SelectedIndexChanged += this.listView1_SelectedIndexChanged;
            this.listView1.KeyDown += this.listView1_KeyDown;
            this.listView1.KeyPress += this.listView1_KeyPress;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Tag";
            this.columnHeader2.Width = 600;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 300;
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new ToolStripItem[] { this.tsbReload, this.toolStripSeparator1, this.tsbSpike, this.toolStripSeparator4, this.tsbStartProcess, this.tsbStopProcess, this.toolStripSeparator3, this.tsbCheckAll, this.tsbCheckSelected, this.tstbFilter, this.toolStripSeparator2, this.tsbFocusChecked, this.tsbFocusReflexArc, this.tsbHideSelectedTags, this.tsbCopyIds });
            this.toolStrip1.Location = new Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new Size(800, 25);
            this.toolStrip1.TabIndex = 3;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbReload
            // 
            this.tsbReload.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbReload.Image = (Image)resources.GetObject("tsbReload.Image");
            this.tsbReload.ImageTransparentColor = Color.Magenta;
            this.tsbReload.Name = "tsbReload";
            this.tsbReload.Size = new Size(23, 22);
            this.tsbReload.Text = "toolStripButton1";
            this.tsbReload.ToolTipText = "Reload";
            this.tsbReload.Click += this.tsbReload_Click;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(6, 25);
            // 
            // tsbSpike
            // 
            this.tsbSpike.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbSpike.Image = (Image)resources.GetObject("tsbSpike.Image");
            this.tsbSpike.ImageTransparentColor = Color.Magenta;
            this.tsbSpike.Name = "tsbSpike";
            this.tsbSpike.Size = new Size(23, 22);
            this.tsbSpike.Text = "Spike";
            this.tsbSpike.Click += this.tsbSpike_Click;
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new Size(6, 25);
            // 
            // tsbStartProcess
            // 
            this.tsbStartProcess.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbStartProcess.DropDownItems.AddRange(new ToolStripItem[] { this.mnuStartProcessDoUntil, this.mnuStartProcessAddition, this.subtractionToolStripMenuItem, this.toolStripMenuItem2, this.toolStripMenuItem3, this.toolStripMenuItem4, this.toolStripMenuItem1, this.setTimerIntervalToolStripMenuItem });
            this.tsbStartProcess.Image = (Image)resources.GetObject("tsbStartProcess.Image");
            this.tsbStartProcess.ImageTransparentColor = Color.Magenta;
            this.tsbStartProcess.Name = "tsbStartProcess";
            this.tsbStartProcess.Size = new Size(29, 22);
            this.tsbStartProcess.Text = "Start Process";
            this.tsbStartProcess.ToolTipText = "Start Process";
            // 
            // mnuStartProcessDoUntil
            // 
            this.mnuStartProcessDoUntil.Name = "mnuStartProcessDoUntil";
            this.mnuStartProcessDoUntil.Size = new Size(180, 22);
            this.mnuStartProcessDoUntil.Text = "Do Until...";
            this.mnuStartProcessDoUntil.Click += this.mnuStartProcessDoUntil_Click;
            // 
            // mnuStartProcessAddition
            // 
            this.mnuStartProcessAddition.DropDownItems.AddRange(new ToolStripItem[] { this.sequentialToolStripMenuItem, this.dynamicToolStripMenuItem });
            this.mnuStartProcessAddition.Name = "mnuStartProcessAddition";
            this.mnuStartProcessAddition.Size = new Size(180, 22);
            this.mnuStartProcessAddition.Text = "Addition";
            // 
            // sequentialToolStripMenuItem
            // 
            this.sequentialToolStripMenuItem.Name = "sequentialToolStripMenuItem";
            this.sequentialToolStripMenuItem.Size = new Size(129, 22);
            this.sequentialToolStripMenuItem.Text = "Sequential";
            this.sequentialToolStripMenuItem.Click += this.mnuStartProcessAddition_Click;
            // 
            // dynamicToolStripMenuItem
            // 
            this.dynamicToolStripMenuItem.Name = "dynamicToolStripMenuItem";
            this.dynamicToolStripMenuItem.Size = new Size(129, 22);
            this.dynamicToolStripMenuItem.Text = "Dynamic";
            this.dynamicToolStripMenuItem.Click += this.dynamicToolStripMenuItem_Click;
            // 
            // subtractionToolStripMenuItem
            // 
            this.subtractionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { this.mnuSubtractionDynamic });
            this.subtractionToolStripMenuItem.Name = "subtractionToolStripMenuItem";
            this.subtractionToolStripMenuItem.Size = new Size(180, 22);
            this.subtractionToolStripMenuItem.Text = "Subtraction";
            // 
            // mnuSubtractionDynamic
            // 
            this.mnuSubtractionDynamic.Name = "mnuSubtractionDynamic";
            this.mnuSubtractionDynamic.Size = new Size(121, 22);
            this.mnuSubtractionDynamic.Text = "Dynamic";
            this.mnuSubtractionDynamic.Click += this.mnuSubtractionDynamic_Click;
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { this.dynamicMultiplicationToolStripMenuItem });
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new Size(180, 22);
            this.toolStripMenuItem2.Text = "Multiplication";
            // 
            // dynamicMultiplicationToolStripMenuItem
            // 
            this.dynamicMultiplicationToolStripMenuItem.Name = "dynamicMultiplicationToolStripMenuItem";
            this.dynamicMultiplicationToolStripMenuItem.Size = new Size(180, 22);
            this.dynamicMultiplicationToolStripMenuItem.Text = "Dynamic";
            this.dynamicMultiplicationToolStripMenuItem.Click += this.dynamicMultiplicationToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { this.comparatorToolStripMenuItem });
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new Size(180, 22);
            this.toolStripMenuItem3.Text = "Comparison";
            // 
            // comparatorToolStripMenuItem
            // 
            this.comparatorToolStripMenuItem.Name = "comparatorToolStripMenuItem";
            this.comparatorToolStripMenuItem.Size = new Size(180, 22);
            this.comparatorToolStripMenuItem.Text = "Dynamic";
            this.comparatorToolStripMenuItem.Click += this.comparatorToolStripMenuItem_Click;
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.DropDownItems.AddRange(new ToolStripItem[] { this.dynamicDivisionToolStripMenuItem1 });
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new Size(180, 22);
            this.toolStripMenuItem4.Text = "Division";
            // 
            // dynamicDivisionToolStripMenuItem1
            // 
            this.dynamicDivisionToolStripMenuItem1.Name = "dynamicDivisionToolStripMenuItem1";
            this.dynamicDivisionToolStripMenuItem1.Size = new Size(121, 22);
            this.dynamicDivisionToolStripMenuItem1.Text = "Dynamic";
            this.dynamicDivisionToolStripMenuItem1.Click += this.dynamicDivisionToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new Size(177, 6);
            // 
            // setTimerIntervalToolStripMenuItem
            // 
            this.setTimerIntervalToolStripMenuItem.Name = "setTimerIntervalToolStripMenuItem";
            this.setTimerIntervalToolStripMenuItem.Size = new Size(180, 22);
            this.setTimerIntervalToolStripMenuItem.Text = "Set timer interval...";
            this.setTimerIntervalToolStripMenuItem.Click += this.setTimerIntervalToolStripMenuItem_Click;
            // 
            // tsbStopProcess
            // 
            this.tsbStopProcess.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbStopProcess.Image = (Image)resources.GetObject("tsbStopProcess.Image");
            this.tsbStopProcess.ImageTransparentColor = Color.Magenta;
            this.tsbStopProcess.Name = "tsbStopProcess";
            this.tsbStopProcess.Size = new Size(23, 22);
            this.tsbStopProcess.Text = "Stop Process";
            this.tsbStopProcess.ToolTipText = "Stop Process";
            this.tsbStopProcess.Click += this.tsbStopProcess_Click;
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new Size(6, 25);
            // 
            // tsbCheckAll
            // 
            this.tsbCheckAll.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbCheckAll.Image = (Image)resources.GetObject("tsbCheckAll.Image");
            this.tsbCheckAll.ImageTransparentColor = Color.Magenta;
            this.tsbCheckAll.Name = "tsbCheckAll";
            this.tsbCheckAll.Size = new Size(23, 22);
            this.tsbCheckAll.Text = "toolStripButton1";
            this.tsbCheckAll.ToolTipText = "Check/Uncheck All";
            this.tsbCheckAll.Click += this.tsbCheckAll_Click;
            // 
            // tsbCheckSelected
            // 
            this.tsbCheckSelected.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbCheckSelected.Image = (Image)resources.GetObject("tsbCheckSelected.Image");
            this.tsbCheckSelected.ImageTransparentColor = Color.Magenta;
            this.tsbCheckSelected.Name = "tsbCheckSelected";
            this.tsbCheckSelected.Size = new Size(23, 22);
            this.tsbCheckSelected.Text = "toolStripButton1";
            this.tsbCheckSelected.ToolTipText = "Check/Uncheck Selected";
            this.tsbCheckSelected.Click += this.tsbCheckSelected_Click;
            // 
            // tstbFilter
            // 
            this.tstbFilter.Name = "tstbFilter";
            this.tstbFilter.Size = new Size(100, 25);
            this.tstbFilter.TextChanged += this.tstbFilter_TextChanged;
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new Size(6, 25);
            // 
            // tsbFocusChecked
            // 
            this.tsbFocusChecked.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbFocusChecked.Image = (Image)resources.GetObject("tsbFocusChecked.Image");
            this.tsbFocusChecked.ImageTransparentColor = Color.Magenta;
            this.tsbFocusChecked.Name = "tsbFocusChecked";
            this.tsbFocusChecked.Size = new Size(23, 22);
            this.tsbFocusChecked.Text = "Focus Checked";
            this.tsbFocusChecked.Click += this.tsbFocusChecked_Click;
            // 
            // tsbFocusReflexArc
            // 
            this.tsbFocusReflexArc.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbFocusReflexArc.Image = (Image)resources.GetObject("tsbFocusReflexArc.Image");
            this.tsbFocusReflexArc.ImageTransparentColor = Color.Magenta;
            this.tsbFocusReflexArc.Name = "tsbFocusReflexArc";
            this.tsbFocusReflexArc.Size = new Size(23, 22);
            this.tsbFocusReflexArc.Text = "toolStripButton1";
            this.tsbFocusReflexArc.ToolTipText = "Focus Reflex Arc in Graph";
            this.tsbFocusReflexArc.Click += this.tsbFocusReflexArc_Click;
            // 
            // tsbHideSelectedTags
            // 
            this.tsbHideSelectedTags.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbHideSelectedTags.DropDownItems.AddRange(new ToolStripItem[] { this.hideSelectedTagsToolStripMenuItem, this.mnuHideLogicGatesInterneuronsTags });
            this.tsbHideSelectedTags.Image = (Image)resources.GetObject("tsbHideSelectedTags.Image");
            this.tsbHideSelectedTags.ImageTransparentColor = Color.Magenta;
            this.tsbHideSelectedTags.Name = "tsbHideSelectedTags";
            this.tsbHideSelectedTags.Size = new Size(29, 22);
            this.tsbHideSelectedTags.Text = "toolStripButton1";
            this.tsbHideSelectedTags.ToolTipText = "Hide Selected Tags in Graph";
            // 
            // hideSelectedTagsToolStripMenuItem
            // 
            this.hideSelectedTagsToolStripMenuItem.Name = "hideSelectedTagsToolStripMenuItem";
            this.hideSelectedTagsToolStripMenuItem.Size = new Size(259, 22);
            this.hideSelectedTagsToolStripMenuItem.Text = "Hide Selected Tags";
            this.hideSelectedTagsToolStripMenuItem.Click += this.tsbHideSelectedTags_Click;
            // 
            // mnuHideLogicGatesInterneuronsTags
            // 
            this.mnuHideLogicGatesInterneuronsTags.Name = "mnuHideLogicGatesInterneuronsTags";
            this.mnuHideLogicGatesInterneuronsTags.Size = new Size(259, 22);
            this.mnuHideLogicGatesInterneuronsTags.Text = "Hide Logic Gates Interneurons Tags";
            this.mnuHideLogicGatesInterneuronsTags.Click += this.mnuHideLogicGatesInterneuronsTags_Click;
            // 
            // tsbCopyIds
            // 
            this.tsbCopyIds.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbCopyIds.Image = (Image)resources.GetObject("tsbCopyIds.Image");
            this.tsbCopyIds.ImageTransparentColor = Color.Magenta;
            this.tsbCopyIds.Name = "tsbCopyIds";
            this.tsbCopyIds.Size = new Size(58, 22);
            this.tsbCopyIds.Text = "Copy IDs";
            this.tsbCopyIds.Click += this.tsbCopyIds_Click;
            // 
            // timer1
            // 
            this.timer1.Tick += this.timer1_Tick;
            // 
            // frmTree
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "frmTree";
            this.Text = "Tree";
            this.Load += this.frmTree_Load;
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ListView listView1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader1;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbReload;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tsbCheckAll;
        private ToolStripButton tsbCheckSelected;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbFocusReflexArc;
        private ToolStripButton tsbSpike;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripTextBox tstbFilter;
        private ToolStripButton tsbFocusChecked;
        private ToolStripButton tsbCopyIds;
        private ToolStripDropDownButton tsbStartProcess;
        private ToolStripMenuItem mnuStartProcessDoUntil;
        private ToolStripButton tsbStopProcess;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripDropDownButton tsbHideSelectedTags;
        private ToolStripMenuItem hideSelectedTagsToolStripMenuItem;
        private ToolStripMenuItem mnuHideLogicGatesInterneuronsTags;
        private ToolStripMenuItem mnuStartProcessAddition;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem setTimerIntervalToolStripMenuItem;
        private ToolStripMenuItem sequentialToolStripMenuItem;
        private ToolStripMenuItem dynamicToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem dynamicMultiplicationToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem comparatorToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private ToolStripMenuItem subtractionToolStripMenuItem;
        private ToolStripMenuItem mnuSubtractionDynamic;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem dynamicDivisionToolStripMenuItem1;
    }
}
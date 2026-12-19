namespace ei8.Prototypes.HelloWorm
{
    partial class frmProjectExplorer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProjectExplorer));
            this.treeView = new TreeView();
            this.imageList1 = new ImageList(this.components);
            this.toolStrip1 = new ToolStrip();
            this.tsbReload = new ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeView
            // 
            this.treeView.Dock = DockStyle.Fill;
            this.treeView.ImageIndex = 0;
            this.treeView.ImageList = this.imageList1;
            this.treeView.Indent = 19;
            this.treeView.Location = new Point(0, 25);
            this.treeView.Name = "treeView";
            this.treeView.SelectedImageIndex = 4;
            this.treeView.ShowRootLines = false;
            this.treeView.Size = new Size(800, 425);
            this.treeView.TabIndex = 0;
            this.treeView.AfterSelect += this.treeView_AfterSelect;
            this.treeView.NodeMouseDoubleClick += this.treeView_NodeMouseDoubleClick;
            this.treeView.KeyDown += this.treeView_KeyDown;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = ColorDepth.Depth32Bit;
            this.imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            this.imageList1.TransparentColor = Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-refrigerator-15.png");
            this.imageList1.Images.SetKeyName(1, "icons8-petri-dish-15.png");
            this.imageList1.Images.SetKeyName(2, "icons8-bacteria-15.png");
            this.imageList1.Images.SetKeyName(3, "icons8-worm-16.png");
            this.imageList1.Images.SetKeyName(4, "icons8-nose-15.png");
            this.imageList1.Images.SetKeyName(5, "icons8-10%-15.png");
            this.imageList1.Images.SetKeyName(6, "icons8-table-15.png");
            this.imageList1.Images.SetKeyName(7, "icons8-calculator-15.png");
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new ToolStripItem[] { this.tsbReload });
            this.toolStrip1.Location = new Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new Size(800, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbReload
            // 
            this.tsbReload.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tsbReload.Image = (Image)resources.GetObject("tsbReload.Image");
            this.tsbReload.ImageTransparentColor = Color.Magenta;
            this.tsbReload.Name = "tsbReload";
            this.tsbReload.Size = new Size(23, 22);
            this.tsbReload.ToolTipText = "Reload";
            this.tsbReload.Click += this.tsbReload_Click;
            // 
            // frmProjectExplorer
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Controls.Add(this.treeView);
            this.Controls.Add(this.toolStrip1);
            this.Name = "frmProjectExplorer";
            this.Text = "Project Explorer";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TreeView treeView;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbReload;
        private ImageList imageList1;
    }
}
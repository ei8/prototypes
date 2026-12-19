namespace ei8.Prototypes.HelloWorm
{
    partial class frmCalculator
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
            this.txtOperand1 = new TextBox();
            this.btnClear = new Button();
            this.txtOperand2 = new TextBox();
            this.txtResult = new TextBox();
            this.rdoAdd = new RadioButton();
            this.rdoSubtract = new RadioButton();
            this.rdoMultiply = new RadioButton();
            this.rdoDivide = new RadioButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtResult2 = new TextBox();
            this.SuspendLayout();
            // 
            // txtOperand1
            // 
            this.txtOperand1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtOperand1.BorderStyle = BorderStyle.FixedSingle;
            this.txtOperand1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtOperand1.Location = new Point(12, 58);
            this.txtOperand1.Name = "txtOperand1";
            this.txtOperand1.Size = new Size(480, 46);
            this.txtOperand1.TabIndex = 0;
            this.txtOperand1.Text = "0";
            this.txtOperand1.TextAlign = HorizontalAlignment.Right;
            // 
            // btnClear
            // 
            this.btnClear.Font = new Font("Segoe UI", 14.25F);
            this.btnClear.Location = new Point(12, 12);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(75, 40);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "C";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += this.btnClear_Click;
            // 
            // txtOperand2
            // 
            this.txtOperand2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtOperand2.BorderStyle = BorderStyle.FixedSingle;
            this.txtOperand2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtOperand2.Location = new Point(12, 110);
            this.txtOperand2.Name = "txtOperand2";
            this.txtOperand2.Size = new Size(480, 46);
            this.txtOperand2.TabIndex = 1;
            this.txtOperand2.Text = "0";
            this.txtOperand2.TextAlign = HorizontalAlignment.Right;
            // 
            // txtResult
            // 
            this.txtResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtResult.BorderStyle = BorderStyle.FixedSingle;
            this.txtResult.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtResult.Location = new Point(12, 165);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new Size(480, 46);
            this.txtResult.TabIndex = 19;
            this.txtResult.Text = "0";
            this.txtResult.TextAlign = HorizontalAlignment.Right;
            // 
            // rdoAdd
            // 
            this.rdoAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.rdoAdd.AutoSize = true;
            this.rdoAdd.Checked = true;
            this.rdoAdd.Location = new Point(189, 26);
            this.rdoAdd.Name = "rdoAdd";
            this.rdoAdd.Size = new Size(47, 19);
            this.rdoAdd.TabIndex = 2;
            this.rdoAdd.TabStop = true;
            this.rdoAdd.Text = "&Add";
            this.rdoAdd.UseVisualStyleBackColor = true;
            // 
            // rdoSubtract
            // 
            this.rdoSubtract.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.rdoSubtract.AutoSize = true;
            this.rdoSubtract.Location = new Point(256, 26);
            this.rdoSubtract.Name = "rdoSubtract";
            this.rdoSubtract.Size = new Size(69, 19);
            this.rdoSubtract.TabIndex = 3;
            this.rdoSubtract.Text = "&Subtract";
            this.rdoSubtract.UseVisualStyleBackColor = true;
            // 
            // rdoMultiply
            // 
            this.rdoMultiply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.rdoMultiply.AutoSize = true;
            this.rdoMultiply.Location = new Point(345, 26);
            this.rdoMultiply.Name = "rdoMultiply";
            this.rdoMultiply.Size = new Size(69, 19);
            this.rdoMultiply.TabIndex = 4;
            this.rdoMultiply.Text = "&Multiply";
            this.rdoMultiply.UseVisualStyleBackColor = true;
            // 
            // rdoDivide
            // 
            this.rdoDivide.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.rdoDivide.AutoSize = true;
            this.rdoDivide.Location = new Point(434, 26);
            this.rdoDivide.Name = "rdoDivide";
            this.rdoDivide.Size = new Size(58, 19);
            this.rdoDivide.TabIndex = 5;
            this.rdoDivide.Text = "&Divide";
            this.rdoDivide.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            this.timer1.Tick += this.timer1_Tick;
            // 
            // txtResult2
            // 
            this.txtResult2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtResult2.BorderStyle = BorderStyle.FixedSingle;
            this.txtResult2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtResult2.Location = new Point(12, 220);
            this.txtResult2.Name = "txtResult2";
            this.txtResult2.ReadOnly = true;
            this.txtResult2.Size = new Size(480, 46);
            this.txtResult2.TabIndex = 20;
            this.txtResult2.Text = "0";
            this.txtResult2.TextAlign = HorizontalAlignment.Right;
            // 
            // frmCalculator
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(504, 278);
            this.Controls.Add(this.txtResult2);
            this.Controls.Add(this.rdoDivide);
            this.Controls.Add(this.rdoMultiply);
            this.Controls.Add(this.rdoSubtract);
            this.Controls.Add(this.rdoAdd);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.txtOperand2);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtOperand1);
            this.MinimumSize = new Size(520, 317);
            this.Name = "frmCalculator";
            this.Text = "Calculator";
            this.Load += this.frmCalculator_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private TextBox txtOperand1;
        private Button btnMultiplication;
        private Button btnSubtraction;
        private Button btnAddition;
        private Button btnDivision;
        private Button btnClear;
        private TextBox txtOperand2;
        private TextBox txtResult;
        private RadioButton rdoAdd;
        private RadioButton rdoSubtract;
        private RadioButton rdoMultiply;
        private RadioButton rdoDivide;
        private System.Windows.Forms.Timer timer1;
        private TextBox txtResult2;
    }
}
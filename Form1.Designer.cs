namespace LAB1_HABAGAT_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            buttonSL1 = new Button();
            progressBarSL1 = new ProgressBar();
            labelSL1 = new Label();
            panel2 = new Panel();
            buttonST1 = new Button();
            progressBarST1 = new ProgressBar();
            labelSL2 = new Label();
            panel3 = new Panel();
            buttonSL2 = new Button();
            progressBarSL2 = new ProgressBar();
            labelSL3 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(buttonSL1);
            panel1.Controls.Add(progressBarSL1);
            panel1.Controls.Add(labelSL1);
            panel1.Location = new Point(125, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(636, 106);
            panel1.TabIndex = 0;
            // 
            // buttonSL1
            // 
            buttonSL1.Location = new Point(513, 33);
            buttonSL1.Name = "buttonSL1";
            buttonSL1.Size = new Size(109, 51);
            buttonSL1.TabIndex = 2;
            buttonSL1.Text = "TURN ON";
            buttonSL1.UseVisualStyleBackColor = true;
            // 
            // progressBarSL1
            // 
            progressBarSL1.Location = new Point(109, 61);
            progressBarSL1.Name = "progressBarSL1";
            progressBarSL1.Size = new Size(381, 23);
            progressBarSL1.TabIndex = 1;
            // 
            // labelSL1
            // 
            labelSL1.AutoSize = true;
            labelSL1.BackColor = Color.Transparent;
            labelSL1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL1.Location = new Point(18, 21);
            labelSL1.Name = "labelSL1";
            labelSL1.Size = new Size(120, 21);
            labelSL1.TabIndex = 0;
            labelSL1.Text = "Smart Light #1";
            // 
            // panel2
            // 
            panel2.BackColor = Color.RoyalBlue;
            panel2.Controls.Add(buttonST1);
            panel2.Controls.Add(progressBarST1);
            panel2.Controls.Add(labelSL2);
            panel2.Location = new Point(125, 163);
            panel2.Name = "panel2";
            panel2.Size = new Size(636, 106);
            panel2.TabIndex = 1;
            // 
            // buttonST1
            // 
            buttonST1.Location = new Point(513, 33);
            buttonST1.Name = "buttonST1";
            buttonST1.Size = new Size(109, 51);
            buttonST1.TabIndex = 2;
            buttonST1.Text = "TURN ON";
            buttonST1.UseVisualStyleBackColor = true;
            // 
            // progressBarST1
            // 
            progressBarST1.Location = new Point(109, 61);
            progressBarST1.Name = "progressBarST1";
            progressBarST1.Size = new Size(381, 23);
            progressBarST1.TabIndex = 1;
            // 
            // labelSL2
            // 
            labelSL2.AutoSize = true;
            labelSL2.BackColor = Color.Transparent;
            labelSL2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL2.Location = new Point(18, 21);
            labelSL2.Name = "labelSL2";
            labelSL2.Size = new Size(168, 21);
            labelSL2.TabIndex = 0;
            labelSL2.Text = "Smart Thermostat #1";
            // 
            // panel3
            // 
            panel3.BackColor = Color.SteelBlue;
            panel3.Controls.Add(buttonSL2);
            panel3.Controls.Add(progressBarSL2);
            panel3.Controls.Add(labelSL3);
            panel3.Location = new Point(125, 302);
            panel3.Name = "panel3";
            panel3.Size = new Size(636, 106);
            panel3.TabIndex = 3;
            // 
            // buttonSL2
            // 
            buttonSL2.Location = new Point(513, 33);
            buttonSL2.Name = "buttonSL2";
            buttonSL2.Size = new Size(109, 51);
            buttonSL2.TabIndex = 2;
            buttonSL2.Text = "TURN ON";
            buttonSL2.UseVisualStyleBackColor = true;
            // 
            // progressBarSL2
            // 
            progressBarSL2.Location = new Point(109, 61);
            progressBarSL2.Name = "progressBarSL2";
            progressBarSL2.Size = new Size(381, 23);
            progressBarSL2.TabIndex = 1;
            // 
            // labelSL3
            // 
            labelSL3.AutoSize = true;
            labelSL3.BackColor = Color.Transparent;
            labelSL3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSL3.Location = new Point(18, 21);
            labelSL3.Name = "labelSL3";
            labelSL3.Size = new Size(120, 21);
            labelSL3.TabIndex = 0;
            labelSL3.Text = "Smart Light #2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(125, 432);
            label4.Name = "label4";
            label4.Size = new Size(74, 21);
            label4.TabIndex = 4;
            label4.Text = "Progress";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(842, 562);
            Controls.Add(label4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelSL1;
        private Button buttonSL1;
        private ProgressBar progressBarSL1;
        private Panel panel2;
        private Button buttonST1;
        private ProgressBar progressBarST1;
        private Label labelSL2;
        private Panel panel3;
        private Button buttonSL2;
        private ProgressBar progressBarSL2;
        private Label labelSL3;
        private Label label4;
    }
}

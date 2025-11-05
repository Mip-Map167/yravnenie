namespace yravnenie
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageBisection = new System.Windows.Forms.TabPage();
            this.tabPageFixedPoint = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageBisection);
            this.tabControl1.Controls.Add(this.tabPageFixedPoint);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(984, 561);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageBisection
            // 
            this.tabPageBisection.Location = new System.Drawing.Point(4, 24);
            this.tabPageBisection.Name = "tabPageBisection";
            this.tabPageBisection.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBisection.Size = new System.Drawing.Size(976, 533);
            this.tabPageBisection.TabIndex = 0;
            this.tabPageBisection.Text = "Метод дихотомии";
            this.tabPageBisection.UseVisualStyleBackColor = true;
            // 
            // labelRootBisection
            // 
            this.labelRootBisection = new System.Windows.Forms.Label();
            this.labelRootBisection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRootBisection.AutoSize = true;
            this.labelRootBisection.Location = new System.Drawing.Point(548, 14);
            this.labelRootBisection.Name = "labelRootBisection";
            this.labelRootBisection.Size = new System.Drawing.Size(0, 15);
            this.labelRootBisection.TabIndex = 10;
            // 
            // listBisection
            // 
            this.listBisection = new System.Windows.Forms.ListView();
            this.colIter = new System.Windows.Forms.ColumnHeader();
            this.colA = new System.Windows.Forms.ColumnHeader();
            this.colB = new System.Windows.Forms.ColumnHeader();
            this.colC = new System.Windows.Forms.ColumnHeader();
            this.colFc = new System.Windows.Forms.ColumnHeader();
            this.colErr = new System.Windows.Forms.ColumnHeader();
            this.listBisection.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBisection.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIter,
            this.colA,
            this.colB,
            this.colC,
            this.colFc,
            this.colErr});
            this.listBisection.FullRowSelect = true;
            this.listBisection.GridLines = true;
            this.listBisection.Location = new System.Drawing.Point(16, 72);
            this.listBisection.Name = "listBisection";
            this.listBisection.Size = new System.Drawing.Size(947, 415);
            this.listBisection.TabIndex = 9;
            this.listBisection.UseCompatibleStateImageBehavior = false;
            this.listBisection.View = System.Windows.Forms.View.Details;
            this.colIter.Text = "k";
            this.colIter.Width = 50;
            this.colA.Text = "a";
            this.colA.Width = 130;
            this.colB.Text = "b";
            this.colB.Width = 130;
            this.colC.Text = "c";
            this.colC.Width = 130;
            this.colFc.Text = "f(c)";
            this.colFc.Width = 150;
            this.colErr.Text = "|b-a|";
            this.colErr.Width = 130;
            // 
            // txtEps
            // 
            this.txtEps = new System.Windows.Forms.TextBox();
            this.txtEps.Location = new System.Drawing.Point(548, 32);
            this.txtEps.Name = "txtEps";
            this.txtEps.Size = new System.Drawing.Size(120, 23);
            this.txtEps.TabIndex = 8;
            this.txtEps.Text = "1e-6";
            // 
            // label4
            // 
            this.label4 = new System.Windows.Forms.Label();
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(548, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "Точность ε (например, 1e-6)";
            // 
            // txtB
            // 
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtB.Location = new System.Drawing.Point(432, 32);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(100, 23);
            this.txtB.TabIndex = 6;
            this.txtB.Text = "2";
            // 
            // label3
            // 
            this.label3 = new System.Windows.Forms.Label();
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(432, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Правая граница b";
            // 
            // txtA
            // 
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtA.Location = new System.Drawing.Point(316, 32);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(100, 23);
            this.txtA.TabIndex = 4;
            this.txtA.Text = "1";
            // 
            // label2
            // 
            this.label2 = new System.Windows.Forms.Label();
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(316, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Левая граница a";
            // 
            // label1
            // 
            this.label1 = new System.Windows.Forms.Label();
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "f(x) (напр. x^3 - x - 2)";
            // 
            // txtFx
            // 
            this.txtFx = new System.Windows.Forms.TextBox();
            this.txtFx.Location = new System.Drawing.Point(16, 32);
            this.txtFx.Name = "txtFx";
            this.txtFx.Size = new System.Drawing.Size(280, 23);
            this.txtFx.TabIndex = 1;
            this.txtFx.Text = "x^3 - x - 2";
            // 
            // btnSolveBisection
            // 
            this.btnSolveBisection = new System.Windows.Forms.Button();
            this.btnSolveBisection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSolveBisection.Location = new System.Drawing.Point(835, 16);
            this.btnSolveBisection.Name = "btnSolveBisection";
            this.btnSolveBisection.Size = new System.Drawing.Size(128, 46);
            this.btnSolveBisection.TabIndex = 0;
            this.btnSolveBisection.Text = "Вычислить";
            this.btnSolveBisection.UseVisualStyleBackColor = true;
            this.btnSolveBisection.Click += new System.EventHandler(this.btnSolveBisection_Click);
            // 
            // add controls to tabPageBisection
            // 
            this.tabPageBisection.Controls.Add(this.labelRootBisection);
            this.tabPageBisection.Controls.Add(this.listBisection);
            this.tabPageBisection.Controls.Add(this.txtEps);
            this.tabPageBisection.Controls.Add(this.label4);
            this.tabPageBisection.Controls.Add(this.txtB);
            this.tabPageBisection.Controls.Add(this.label3);
            this.tabPageBisection.Controls.Add(this.txtA);
            this.tabPageBisection.Controls.Add(this.label2);
            this.tabPageBisection.Controls.Add(this.label1);
            this.tabPageBisection.Controls.Add(this.txtFx);
            this.tabPageBisection.Controls.Add(this.btnSolveBisection);
            // 
            // tabPageFixedPoint
            // 
            this.tabPageFixedPoint.Location = new System.Drawing.Point(4, 24);
            this.tabPageFixedPoint.Name = "tabPageFixedPoint";
            this.tabPageFixedPoint.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageFixedPoint.Size = new System.Drawing.Size(976, 533);
            this.tabPageFixedPoint.TabIndex = 1;
            this.tabPageFixedPoint.Text = "Метод итераций";
            this.tabPageFixedPoint.UseVisualStyleBackColor = true;
            // 
            // labelRootFixed
            // 
            this.labelRootFixed = new System.Windows.Forms.Label();
            this.labelRootFixed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRootFixed.AutoSize = true;
            this.labelRootFixed.Location = new System.Drawing.Point(432, 14);
            this.labelRootFixed.Name = "labelRootFixed";
            this.labelRootFixed.Size = new System.Drawing.Size(0, 15);
            this.labelRootFixed.TabIndex = 8;
            // 
            // listFixed
            // 
            this.listFixed = new System.Windows.Forms.ListView();
            this.colIter2 = new System.Windows.Forms.ColumnHeader();
            this.colX = new System.Windows.Forms.ColumnHeader();
            this.colGX = new System.Windows.Forms.ColumnHeader();
            this.colDelta = new System.Windows.Forms.ColumnHeader();
            this.listFixed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listFixed.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIter2,
            this.colX,
            this.colGX,
            this.colDelta});
            this.listFixed.FullRowSelect = true;
            this.listFixed.GridLines = true;
            this.listFixed.Location = new System.Drawing.Point(16, 72);
            this.listFixed.Name = "listFixed";
            this.listFixed.Size = new System.Drawing.Size(947, 415);
            this.listFixed.TabIndex = 7;
            this.listFixed.UseCompatibleStateImageBehavior = false;
            this.listFixed.View = System.Windows.Forms.View.Details;
            this.colIter2.Text = "k";
            this.colIter2.Width = 50;
            this.colX.Text = "x_k";
            this.colX.Width = 200;
            this.colGX.Text = "g(x_k)";
            this.colGX.Width = 200;
            this.colDelta.Text = "|x_{k+1}-x_k|";
            this.colDelta.Width = 200;
            // 
            // txtEps2
            // 
            this.txtEps2 = new System.Windows.Forms.TextBox();
            this.txtEps2.Location = new System.Drawing.Point(432, 32);
            this.txtEps2.Name = "txtEps2";
            this.txtEps2.Size = new System.Drawing.Size(120, 23);
            this.txtEps2.TabIndex = 6;
            this.txtEps2.Text = "1e-6";
            // 
            // label7
            // 
            this.label7 = new System.Windows.Forms.Label();
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(432, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(156, 15);
            this.label7.TabIndex = 5;
            this.label7.Text = "Точность ε (например, 1e-6)";
            // 
            // txtX0
            // 
            this.txtX0 = new System.Windows.Forms.TextBox();
            this.txtX0.Location = new System.Drawing.Point(316, 32);
            this.txtX0.Name = "txtX0";
            this.txtX0.Size = new System.Drawing.Size(100, 23);
            this.txtX0.TabIndex = 4;
            this.txtX0.Text = "1.5";
            // 
            // label6
            // 
            this.label6 = new System.Windows.Forms.Label();
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(316, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 15);
            this.label6.TabIndex = 3;
            this.label6.Text = "Начальное x0";
            // 
            // label5
            // 
            this.label5 = new System.Windows.Forms.Label();
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "g(x) (фиксированные точки x=g(x))";
            // 
            // txtGx
            // 
            this.txtGx = new System.Windows.Forms.TextBox();
            this.txtGx.Location = new System.Drawing.Point(16, 32);
            this.txtGx.Name = "txtGx";
            this.txtGx.Size = new System.Drawing.Size(280, 23);
            this.txtGx.TabIndex = 1;
            this.txtGx.Text = "(x+2)^(1/3)";
            // 
            // btnSolveFixed
            // 
            this.btnSolveFixed = new System.Windows.Forms.Button();
            this.btnSolveFixed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSolveFixed.Location = new System.Drawing.Point(835, 16);
            this.btnSolveFixed.Name = "btnSolveFixed";
            this.btnSolveFixed.Size = new System.Drawing.Size(128, 46);
            this.btnSolveFixed.TabIndex = 0;
            this.btnSolveFixed.Text = "Вычислить";
            this.btnSolveFixed.UseVisualStyleBackColor = true;
            this.btnSolveFixed.Click += new System.EventHandler(this.btnSolveFixed_Click);
            // 
            // add controls to tabPageFixedPoint
            // 
            this.tabPageFixedPoint.Controls.Add(this.labelRootFixed);
            this.tabPageFixedPoint.Controls.Add(this.listFixed);
            this.tabPageFixedPoint.Controls.Add(this.txtEps2);
            this.tabPageFixedPoint.Controls.Add(this.label7);
            this.tabPageFixedPoint.Controls.Add(this.txtX0);
            this.tabPageFixedPoint.Controls.Add(this.label6);
            this.tabPageFixedPoint.Controls.Add(this.label5);
            this.tabPageFixedPoint.Controls.Add(this.txtGx);
            this.tabPageFixedPoint.Controls.Add(this.btnSolveFixed);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(860, 420);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Приближённые решения уравнений";
            this.tabControl1.ResumeLayout(false);
            this.tabPageBisection.ResumeLayout(false);
            this.tabPageBisection.PerformLayout();
            this.tabPageFixedPoint.ResumeLayout(false);
            this.tabPageFixedPoint.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageBisection;
        private System.Windows.Forms.TabPage tabPageFixedPoint;
        private System.Windows.Forms.Label labelRootBisection;
        private System.Windows.Forms.ListView listBisection;
        private System.Windows.Forms.ColumnHeader colIter;
        private System.Windows.Forms.ColumnHeader colA;
        private System.Windows.Forms.ColumnHeader colB;
        private System.Windows.Forms.ColumnHeader colC;
        private System.Windows.Forms.ColumnHeader colFc;
        private System.Windows.Forms.ColumnHeader colErr;
        private System.Windows.Forms.TextBox txtEps;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFx;
        private System.Windows.Forms.Button btnSolveBisection;
        private System.Windows.Forms.Label labelRootFixed;
        private System.Windows.Forms.ListView listFixed;
        private System.Windows.Forms.ColumnHeader colIter2;
        private System.Windows.Forms.ColumnHeader colX;
        private System.Windows.Forms.ColumnHeader colGX;
        private System.Windows.Forms.ColumnHeader colDelta;
        private System.Windows.Forms.TextBox txtEps2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtX0;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGx;
        private System.Windows.Forms.Button btnSolveFixed;
    }
}

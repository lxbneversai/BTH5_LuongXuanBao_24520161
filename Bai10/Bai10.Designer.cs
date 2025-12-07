namespace Bai10
{
    partial class Bai10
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
            pnlDraw = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cbDashStyle = new ComboBox();
            cbWidth = new ComboBox();
            cbLineJoin = new ComboBox();
            cbDashCap = new ComboBox();
            cbStartCap = new ComboBox();
            cbEndCap = new ComboBox();
            SuspendLayout();
            // 
            // pnlDraw
            // 
            pnlDraw.BackColor = Color.White;
            pnlDraw.Location = new Point(355, 0);
            pnlDraw.Name = "pnlDraw";
            pnlDraw.Size = new Size(446, 450);
            pnlDraw.TabIndex = 0;
            pnlDraw.MouseDown += pnlDraw_MouseDown;
            pnlDraw.MouseMove += pnlDraw_MouseMove;
            pnlDraw.MouseUp += pnlDraw_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(106, 28);
            label1.TabIndex = 1;
            label1.Text = "Dash Style:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(12, 90);
            label2.Name = "label2";
            label2.Size = new Size(70, 28);
            label2.TabIndex = 1;
            label2.Text = "Width:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(12, 156);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 1;
            label3.Text = "Line Join:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(12, 218);
            label4.Name = "label4";
            label4.Size = new Size(98, 28);
            label4.TabIndex = 1;
            label4.Text = "Dash Cap:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(12, 286);
            label5.Name = "label5";
            label5.Size = new Size(96, 28);
            label5.TabIndex = 1;
            label5.Text = "Start Cap:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label6.Location = new Point(12, 355);
            label6.Name = "label6";
            label6.Size = new Size(88, 28);
            label6.TabIndex = 1;
            label6.Text = "End Cap:";
            // 
            // cbDashStyle
            // 
            cbDashStyle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbDashStyle.FormattingEnabled = true;
            cbDashStyle.Location = new Point(134, 31);
            cbDashStyle.Name = "cbDashStyle";
            cbDashStyle.Size = new Size(179, 31);
            cbDashStyle.TabIndex = 2;
            // 
            // cbWidth
            // 
            cbWidth.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbWidth.FormattingEnabled = true;
            cbWidth.Location = new Point(134, 90);
            cbWidth.Name = "cbWidth";
            cbWidth.Size = new Size(179, 31);
            cbWidth.TabIndex = 2;
            // 
            // cbLineJoin
            // 
            cbLineJoin.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbLineJoin.FormattingEnabled = true;
            cbLineJoin.Location = new Point(134, 156);
            cbLineJoin.Name = "cbLineJoin";
            cbLineJoin.Size = new Size(179, 31);
            cbLineJoin.TabIndex = 2;
            // 
            // cbDashCap
            // 
            cbDashCap.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbDashCap.FormattingEnabled = true;
            cbDashCap.Location = new Point(134, 220);
            cbDashCap.Name = "cbDashCap";
            cbDashCap.Size = new Size(179, 31);
            cbDashCap.TabIndex = 2;
            // 
            // cbStartCap
            // 
            cbStartCap.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbStartCap.FormattingEnabled = true;
            cbStartCap.Location = new Point(134, 288);
            cbStartCap.Name = "cbStartCap";
            cbStartCap.Size = new Size(179, 31);
            cbStartCap.TabIndex = 2;
            // 
            // cbEndCap
            // 
            cbEndCap.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbEndCap.FormattingEnabled = true;
            cbEndCap.Location = new Point(134, 357);
            cbEndCap.Name = "cbEndCap";
            cbEndCap.Size = new Size(179, 31);
            cbEndCap.TabIndex = 2;
            // 
            // Bai10
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGoldenrodYellow;
            ClientSize = new Size(800, 450);
            Controls.Add(cbEndCap);
            Controls.Add(cbStartCap);
            Controls.Add(cbDashCap);
            Controls.Add(cbLineJoin);
            Controls.Add(cbWidth);
            Controls.Add(cbDashStyle);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pnlDraw);
            Name = "Bai10";
            Text = "Form1";
            Load += Bai10_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDraw;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cbDashStyle;
        private ComboBox cbWidth;
        private ComboBox cbLineJoin;
        private ComboBox cbDashCap;
        private ComboBox cbStartCap;
        private ComboBox cbEndCap;
    }
}

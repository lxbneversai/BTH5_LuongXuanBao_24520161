namespace Bai04
{
    partial class Bai04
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bai04));
            label1 = new Label();
            cbFont = new ComboBox();
            label2 = new Label();
            cbSize = new ComboBox();
            ckBold = new CheckBox();
            ckItalic = new CheckBox();
            ckUnderline = new CheckBox();
            label3 = new Label();
            btnColor = new Button();
            groupBox1 = new GroupBox();
            btnRight = new RadioButton();
            btnCenter = new RadioButton();
            btnLeft = new RadioButton();
            txtText = new TextBox();
            colorDialog1 = new ColorDialog();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(12, 42);
            label1.Name = "label1";
            label1.Size = new Size(59, 31);
            label1.TabIndex = 0;
            label1.Text = "Font";
            // 
            // cbFont
            // 
            cbFont.FormattingEnabled = true;
            cbFont.Location = new Point(77, 48);
            cbFont.Name = "cbFont";
            cbFont.Size = new Size(151, 28);
            cbFont.TabIndex = 1;
            cbFont.SelectedIndexChanged += cbFont_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(264, 48);
            label2.Name = "label2";
            label2.Size = new Size(54, 31);
            label2.TabIndex = 0;
            label2.Text = "Size";
            // 
            // cbSize
            // 
            cbSize.FormattingEnabled = true;
            cbSize.Location = new Point(324, 48);
            cbSize.Name = "cbSize";
            cbSize.Size = new Size(97, 28);
            cbSize.TabIndex = 2;
            cbSize.SelectedIndexChanged += cbSize_SelectedIndexChanged;
            // 
            // ckBold
            // 
            ckBold.AutoSize = true;
            ckBold.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            ckBold.Image = (Image)resources.GetObject("ckBold.Image");
            ckBold.Location = new Point(12, 90);
            ckBold.Name = "ckBold";
            ckBold.Size = new Size(48, 30);
            ckBold.TabIndex = 3;
            ckBold.UseVisualStyleBackColor = true;
            ckBold.CheckedChanged += ckBold_CheckedChanged;
            // 
            // ckItalic
            // 
            ckItalic.AutoSize = true;
            ckItalic.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            ckItalic.Image = Properties.Resources._4cb5e0c6_d177_45d1_8016_372240b2e19e;
            ckItalic.Location = new Point(66, 90);
            ckItalic.Name = "ckItalic";
            ckItalic.Size = new Size(48, 30);
            ckItalic.TabIndex = 3;
            ckItalic.UseVisualStyleBackColor = true;
            ckItalic.CheckedChanged += ckItalic_CheckedChanged;
            // 
            // ckUnderline
            // 
            ckUnderline.AutoSize = true;
            ckUnderline.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            ckUnderline.Image = Properties.Resources._4b4cbac4_91f8_45ab_b7e8_4366daf56f22;
            ckUnderline.Location = new Point(120, 90);
            ckUnderline.Name = "ckUnderline";
            ckUnderline.Size = new Size(48, 30);
            ckUnderline.TabIndex = 3;
            ckUnderline.UseVisualStyleBackColor = true;
            ckUnderline.CheckedChanged += ckUnderline_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(250, 90);
            label3.Name = "label3";
            label3.Size = new Size(68, 31);
            label3.TabIndex = 0;
            label3.Text = "Color";
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.DeepPink;
            btnColor.Location = new Point(324, 88);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(42, 33);
            btnColor.TabIndex = 4;
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRight);
            groupBox1.Controls.Add(btnCenter);
            groupBox1.Controls.Add(btnLeft);
            groupBox1.Location = new Point(12, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(156, 125);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Allign Text";
            // 
            // btnRight
            // 
            btnRight.AutoSize = true;
            btnRight.Location = new Point(18, 86);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(65, 24);
            btnRight.TabIndex = 0;
            btnRight.Text = "Right";
            btnRight.UseVisualStyleBackColor = true;
            btnRight.CheckedChanged += btnRight_CheckedChanged;
            // 
            // btnCenter
            // 
            btnCenter.AutoSize = true;
            btnCenter.Checked = true;
            btnCenter.Location = new Point(18, 56);
            btnCenter.Name = "btnCenter";
            btnCenter.Size = new Size(73, 24);
            btnCenter.TabIndex = 0;
            btnCenter.TabStop = true;
            btnCenter.Text = "Center";
            btnCenter.UseVisualStyleBackColor = true;
            btnCenter.CheckedChanged += btnCenter_CheckedChanged;
            // 
            // btnLeft
            // 
            btnLeft.AutoSize = true;
            btnLeft.Location = new Point(18, 26);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(55, 24);
            btnLeft.TabIndex = 0;
            btnLeft.Text = "Left";
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.CheckedChanged += btnLeft_CheckedChanged;
            // 
            // txtText
            // 
            txtText.BackColor = SystemColors.Window;
            txtText.Font = new System.Drawing.Font("Arial", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtText.ForeColor = Color.DeepPink;
            txtText.Location = new Point(195, 171);
            txtText.Multiline = true;
            txtText.Name = "txtText";
            txtText.Size = new Size(269, 63);
            txtText.TabIndex = 1;
            txtText.Text = "Hello";
            txtText.TextAlign = HorizontalAlignment.Center;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(491, 290);
            Controls.Add(txtText);
            Controls.Add(groupBox1);
            Controls.Add(btnColor);
            Controls.Add(ckUnderline);
            Controls.Add(ckItalic);
            Controls.Add(ckBold);
            Controls.Add(cbSize);
            Controls.Add(cbFont);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbFont;
        private Label label2;
        private ComboBox cbSize;
        private CheckBox ckBold;
        private CheckBox ckItalic;
        private CheckBox ckUnderline;
        private Label label3;
        private Button btnColor;
        private GroupBox groupBox1;
        private RadioButton btnRight;
        private RadioButton btnCenter;
        private RadioButton btnLeft;
        private TextBox txtText;
        private ColorDialog colorDialog1;
    }
}

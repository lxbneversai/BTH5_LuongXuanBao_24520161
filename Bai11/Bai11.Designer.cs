namespace Bai11
{
    partial class Bai11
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
            groupBox1 = new GroupBox();
            btnEllipse = new RadioButton();
            btnRectangle = new RadioButton();
            btnLine = new RadioButton();
            groupBox2 = new GroupBox();
            btnColor = new Button();
            txtWidth = new TextBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            btnLinearGradient = new RadioButton();
            btnTexture = new RadioButton();
            btnHatch = new RadioButton();
            btnSolid = new RadioButton();
            pictureBox1 = new PictureBox();
            colorDialog1 = new ColorDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEllipse);
            groupBox1.Controls.Add(btnRectangle);
            groupBox1.Controls.Add(btnLine);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox1.ForeColor = Color.Blue;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 152);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Shapes";
            // 
            // btnEllipse
            // 
            btnEllipse.AutoSize = true;
            btnEllipse.ForeColor = Color.Black;
            btnEllipse.Location = new Point(28, 96);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(78, 27);
            btnEllipse.TabIndex = 0;
            btnEllipse.TabStop = true;
            btnEllipse.Text = "Ellipse";
            btnEllipse.UseVisualStyleBackColor = true;
            // 
            // btnRectangle
            // 
            btnRectangle.AutoSize = true;
            btnRectangle.ForeColor = Color.Black;
            btnRectangle.Location = new Point(28, 63);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(106, 27);
            btnRectangle.TabIndex = 0;
            btnRectangle.TabStop = true;
            btnRectangle.Text = "Rectangle";
            btnRectangle.UseVisualStyleBackColor = true;
            // 
            // btnLine
            // 
            btnLine.AutoSize = true;
            btnLine.ForeColor = Color.Black;
            btnLine.Location = new Point(28, 30);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(62, 27);
            btnLine.TabIndex = 0;
            btnLine.TabStop = true;
            btnLine.Text = "Line";
            btnLine.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnColor);
            groupBox2.Controls.Add(txtWidth);
            groupBox2.Controls.Add(label1);
            groupBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox2.ForeColor = Color.Blue;
            groupBox2.Location = new Point(12, 186);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 142);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pen";
            // 
            // btnColor
            // 
            btnColor.ForeColor = Color.Black;
            btnColor.Location = new Point(70, 79);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(114, 42);
            btnColor.TabIndex = 2;
            btnColor.Text = "Color...";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // txtWidth
            // 
            txtWidth.BorderStyle = BorderStyle.FixedSingle;
            txtWidth.Location = new Point(81, 23);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(91, 30);
            txtWidth.TabIndex = 1;
            txtWidth.KeyPress += txtWidth_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(6, 26);
            label1.Name = "label1";
            label1.Size = new Size(60, 23);
            label1.TabIndex = 0;
            label1.Text = "Width:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnLinearGradient);
            groupBox3.Controls.Add(btnTexture);
            groupBox3.Controls.Add(btnHatch);
            groupBox3.Controls.Add(btnSolid);
            groupBox3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox3.ForeColor = Color.Blue;
            groupBox3.Location = new Point(12, 352);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(250, 238);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Brushes";
            // 
            // btnLinearGradient
            // 
            btnLinearGradient.AutoSize = true;
            btnLinearGradient.ForeColor = Color.Black;
            btnLinearGradient.Location = new Point(28, 180);
            btnLinearGradient.Name = "btnLinearGradient";
            btnLinearGradient.Size = new Size(186, 27);
            btnLinearGradient.TabIndex = 0;
            btnLinearGradient.TabStop = true;
            btnLinearGradient.Text = "LinearGradientBrush";
            btnLinearGradient.UseVisualStyleBackColor = true;
            // 
            // btnTexture
            // 
            btnTexture.AutoSize = true;
            btnTexture.ForeColor = Color.Black;
            btnTexture.Location = new Point(28, 128);
            btnTexture.Name = "btnTexture";
            btnTexture.Size = new Size(129, 27);
            btnTexture.TabIndex = 0;
            btnTexture.TabStop = true;
            btnTexture.Text = "TextureBrush";
            btnTexture.UseVisualStyleBackColor = true;
            // 
            // btnHatch
            // 
            btnHatch.AutoSize = true;
            btnHatch.ForeColor = Color.Black;
            btnHatch.Location = new Point(28, 82);
            btnHatch.Name = "btnHatch";
            btnHatch.Size = new Size(119, 27);
            btnHatch.TabIndex = 0;
            btnHatch.TabStop = true;
            btnHatch.Text = "HatchBrush";
            btnHatch.UseVisualStyleBackColor = true;
            // 
            // btnSolid
            // 
            btnSolid.AutoSize = true;
            btnSolid.ForeColor = Color.Black;
            btnSolid.Location = new Point(28, 40);
            btnSolid.Name = "btnSolid";
            btnSolid.Size = new Size(111, 27);
            btnSolid.TabIndex = 0;
            btnSolid.TabStop = true;
            btnSolid.Text = "SolidBrush";
            btnSolid.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(298, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(771, 602);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // Bai11
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LemonChiffon;
            ClientSize = new Size(1066, 602);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "Bai11";
            Text = "Bai Thi";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private RadioButton btnEllipse;
        private RadioButton btnRectangle;
        private RadioButton btnLine;
        private GroupBox groupBox2;
        private Label label1;
        private Button btnColor;
        private TextBox txtWidth;
        private GroupBox groupBox3;
        private RadioButton btnTexture;
        private RadioButton btnHatch;
        private RadioButton btnSolid;
        private RadioButton btnLinearGradient;
        private PictureBox pictureBox1;
        private ColorDialog colorDialog1;
    }
}

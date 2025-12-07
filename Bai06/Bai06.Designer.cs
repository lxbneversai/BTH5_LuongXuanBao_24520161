namespace Bai06
{
    partial class Bai06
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
            lstFonts = new ListBox();
            SuspendLayout();
            // 
            // lstFonts
            // 
            lstFonts.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lstFonts.FormattingEnabled = true;
            lstFonts.ItemHeight = 41;
            lstFonts.Location = new Point(29, 35);
            lstFonts.Name = "lstFonts";
            lstFonts.Size = new Size(407, 455);
            lstFonts.TabIndex = 0;
            lstFonts.DrawItem += LstFonts_DrawItem;
            // 
            // Bai06
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 526);
            Controls.Add(lstFonts);
            Name = "Bai06";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstFonts;
    }
}

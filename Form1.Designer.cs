namespace SecondWinForm
{
    partial class Form1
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
            this.btShowPicBox = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btShowPicBox
            // 
            this.btShowPicBox.Location = new System.Drawing.Point(24, 76);
            this.btShowPicBox.Name = "btShowPicBox";
            this.btShowPicBox.Size = new System.Drawing.Size(128, 38);
            this.btShowPicBox.TabIndex = 1;
            this.btShowPicBox.Text = "Show PictureBox";
            this.btShowPicBox.UseVisualStyleBackColor = true;
            this.btShowPicBox.Click += new System.EventHandler(this.btShowPicBox_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btShowPicBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btShowPicBox;
    }
}


namespace SecondWinForm
{
    partial class FrmPictureBox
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelimage = new System.Windows.Forms.Label();
            this.rdbboyimage = new System.Windows.Forms.RadioButton();
            this.rdbbook = new System.Windows.Forms.RadioButton();
            this.rdbPen = new System.Windows.Forms.RadioButton();
            this.rdbgirl = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(220, 86);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(331, 242);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // labelimage
            // 
            this.labelimage.AutoSize = true;
            this.labelimage.Font = new System.Drawing.Font("MV Boli", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelimage.ForeColor = System.Drawing.Color.Red;
            this.labelimage.Location = new System.Drawing.Point(315, 9);
            this.labelimage.Name = "labelimage";
            this.labelimage.Size = new System.Drawing.Size(136, 63);
            this.labelimage.TabIndex = 1;
            this.labelimage.Text = "Title";
            this.labelimage.Click += new System.EventHandler(this.label1_Click);
            // 
            // rdbboyimage
            // 
            this.rdbboyimage.AutoSize = true;
            this.rdbboyimage.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbboyimage.ForeColor = System.Drawing.Color.Red;
            this.rdbboyimage.Location = new System.Drawing.Point(69, 394);
            this.rdbboyimage.Name = "rdbboyimage";
            this.rdbboyimage.Size = new System.Drawing.Size(63, 28);
            this.rdbboyimage.TabIndex = 2;
            this.rdbboyimage.Tag = "BOY";
            this.rdbboyimage.Text = "Boy";
            this.rdbboyimage.UseVisualStyleBackColor = true;
            this.rdbboyimage.CheckedChanged += new System.EventHandler(this.rdbboyimage_CheckedChanged);
            // 
            // rdbbook
            // 
            this.rdbbook.AutoSize = true;
            this.rdbbook.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbbook.ForeColor = System.Drawing.Color.Red;
            this.rdbbook.Location = new System.Drawing.Point(564, 394);
            this.rdbbook.Name = "rdbbook";
            this.rdbbook.Size = new System.Drawing.Size(75, 28);
            this.rdbbook.TabIndex = 3;
            this.rdbbook.Tag = "BOOK";
            this.rdbbook.Text = "Book";
            this.rdbbook.UseVisualStyleBackColor = true;
            this.rdbbook.CheckedChanged += new System.EventHandler(this.rdbbook_CheckedChanged);
            // 
            // rdbPen
            // 
            this.rdbPen.AutoSize = true;
            this.rdbPen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbPen.ForeColor = System.Drawing.Color.Red;
            this.rdbPen.Location = new System.Drawing.Point(386, 394);
            this.rdbPen.Name = "rdbPen";
            this.rdbPen.Size = new System.Drawing.Size(65, 28);
            this.rdbPen.TabIndex = 4;
            this.rdbPen.Tag = "Pen";
            this.rdbPen.Text = "Pen";
            this.rdbPen.UseVisualStyleBackColor = true;
            this.rdbPen.CheckedChanged += new System.EventHandler(this.rdbPen_CheckedChanged);
            // 
            // rdbgirl
            // 
            this.rdbgirl.AutoSize = true;
            this.rdbgirl.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbgirl.ForeColor = System.Drawing.Color.Red;
            this.rdbgirl.Location = new System.Drawing.Point(220, 394);
            this.rdbgirl.Name = "rdbgirl";
            this.rdbgirl.Size = new System.Drawing.Size(60, 28);
            this.rdbgirl.TabIndex = 5;
            this.rdbgirl.Tag = "Girl";
            this.rdbgirl.Text = "Girl";
            this.rdbgirl.UseVisualStyleBackColor = true;
            this.rdbgirl.CheckedChanged += new System.EventHandler(this.rdbgirl_CheckedChanged);
            // 
            // FrmPictureBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rdbgirl);
            this.Controls.Add(this.rdbPen);
            this.Controls.Add(this.rdbbook);
            this.Controls.Add(this.rdbboyimage);
            this.Controls.Add(this.labelimage);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FrmPictureBox";
            this.Text = "FrmPictureBox";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelimage;
        private System.Windows.Forms.RadioButton rdbboyimage;
        private System.Windows.Forms.RadioButton rdbbook;
        private System.Windows.Forms.RadioButton rdbPen;
        private System.Windows.Forms.RadioButton rdbgirl;
    }
}
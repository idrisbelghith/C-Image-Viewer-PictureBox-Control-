using SecondWinForm.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecondWinForm
{
    public partial class FrmPictureBox : Form
    {
        public FrmPictureBox()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rdbboyimage_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.Boy; 
            labelimage.Text =((RadioButton)sender).Tag.ToString(); 
        }

        private void rdbgirl_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.Girl;
            labelimage.Text = ((RadioButton)sender).Tag.ToString();
        }

        private void rdbPen_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.Pen;
            labelimage.Text = ((RadioButton)sender).Tag.ToString();
        }

        private void rdbbook_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Resources.Book; 
            labelimage.Text = ((RadioButton)sender).Tag.ToString();
        }
    }
}

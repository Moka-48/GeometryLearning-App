using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_4
{
    public partial class RectangleInfoForm: Form
    {
        public RectangleInfoForm()
        {
            InitializeComponent();
        }

        private void RectangleInfoForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            LearningForm learningForm = new LearningForm();
            learningForm.Show();
            
        }
    }
}

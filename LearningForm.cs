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
    public partial class LearningForm: Form
    {
        public LearningForm()
        {
            InitializeComponent();
        }

        private void square_Click(object sender, EventArgs e)
        {
            this.Close();
            SquareInfoForm squareInfoForm = new SquareInfoForm();
            squareInfoForm.Show();
        }

        private void rectangle_Click(object sender, EventArgs e)
        {
            this.Hide();
            RectangleInfoForm rectangleInfoForm = new RectangleInfoForm();
            rectangleInfoForm.Show();
        }

        private void triangle_Click(object sender, EventArgs e)
        {
            this.Hide();
            TriangleInfoForm triangleInfoForm = new TriangleInfoForm();
            triangleInfoForm.Show();
        }

        private void circle_Click(object sender, EventArgs e)
        {
            this.Hide();
            CircleInfoForm circleInfoForm = new CircleInfoForm();
            circleInfoForm.Show();
        }

        private void Trapezoid_Click(object sender, EventArgs e)
        {
            this.Hide();
            TrapezoidInfoForm trapezoidInfoForm = new TrapezoidInfoForm();
            trapezoidInfoForm.Show();

        }

        private void Rhombus_Click(object sender, EventArgs e)
        {
            this.Hide();
            RhombusInfoForm rhombusInfoForm = new RhombusInfoForm();
            rhombusInfoForm.ShowDialog();

        }

        private void LearningForm_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            test testForm = new test();
            testForm.Show();
            this.Close();
        }
    }
}

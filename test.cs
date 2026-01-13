using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_4
{
    public partial class test: Form
    {
        public test()
        {
            InitializeComponent();
        }

        int correctAnswers = 0;
        int grade = 0;
        int timeLeftQ1;
        int timeLeftQ2;
        int timeLeftQ3;
        int timeLeftQ4;


        private void start_Click(object sender, EventArgs e)
        {
            start.Hide();
            Q1.Show();
            Q1.BringToFront();
            timerQ1.Enabled = true;
            timeLeftQ1 = 60;
            timerQ1.Start();
        }

        private void right1_Click(object sender, EventArgs e)
        {
            right1.BackColor = Color.LightCoral;
            right1.Enabled = false;
            false1.Enabled = false;
        }

        private void false1_Click(object sender, EventArgs e)
        {
            correctAnswers++;
            grade += 4;
            false1.BackColor = Color.PaleGreen;
            false1.Enabled = false;
            right1.Enabled = false;
        }

        private void right2_Click(object sender, EventArgs e)
        {
            correctAnswers++;
            grade += 4;
            right2.BackColor = Color.PaleGreen;
            right2.Enabled = false;
            false2.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
        }

        private void false2_Click(object sender, EventArgs e)
        {
            false2.BackColor = Color.LightCoral;
            false2.Enabled = false;
            right2.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
        }
        private void right3_Click(object sender, EventArgs e)
        {
            right3.BackColor = Color.LightCoral;
            right3.Enabled = false;
            false3.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
        }

        private void false3_Click(object sender, EventArgs e)
        {
            correctAnswers++;
            grade += 4;
            false3.BackColor = Color.PaleGreen;
            false3.Enabled = false;
            right3.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
        }

        private void right4_Click(object sender, EventArgs e)
        {
            correctAnswers++;
            grade += 4;
            right4.BackColor = Color.PaleGreen;
            right4.Enabled = false;
            false4.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
            right3.Enabled = false;
            false3.Enabled = false;
        }

        private void false4_Click(object sender, EventArgs e)
        {
            false4.BackColor = Color.LightCoral;
            false4.Enabled = false;
            right4.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
            right3.Enabled = false;
            false3.Enabled = false;
        }

        private void right5_Click(object sender, EventArgs e)
        {
            correctAnswers++;
            grade += 4;
            right5.BackColor = Color.PaleGreen;
            right5.Enabled = false;
            false5.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
            right3.Enabled = false;
            false3.Enabled = false;
            right4.Enabled = false;
            false4.Enabled = false;
        }

        private void false5_Click(object sender, EventArgs e)
        {
            false5.BackColor = Color.LightCoral;
            false5.Enabled = false;
            right5.Enabled = false;
            right1.Enabled = false;
            false1.Enabled = false;
            right2.Enabled = false;
            false2.Enabled = false;
            right3.Enabled = false;
            false3.Enabled = false;
            right4.Enabled = false;
            false4.Enabled = false;
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("הנקודות המצוברות :  " + grade);
            Q1.Hide();
            Q2.Show();
            Q2.BringToFront();

            timerQ2.Enabled = true;
            timeLeftQ2 = 60;
            timerQ2.Start();
        }

        private void Q2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" תשובה מצוינת \n צברת עוד 10 נקודות");
            correctAnswers++;
            grade += 10;
            label16.Visible = true;
            radioButton3.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            radioButton4.Enabled = false;
            groupBox2.Visible = true;
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("תשובה אינה נכונה\nהתשובה הנכונה היא ג");
            label17.Visible = true;
            radioButton1.Enabled = false;
            radioButton3.Enabled = false;
            radioButton2.Enabled = false;
            radioButton4.Enabled = false;
            groupBox2.Visible = true;
        }
        private void radioButton7_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" תשובה מצוינת \n צברת עוד 10 נקודות");
            correctAnswers++;
            grade += 10;
            label14.Visible = true;
            radioButton7.Enabled = false;
            radioButton8.Enabled = false;
            radioButton5.Enabled = false;
            radioButton6.Enabled = false;
            continueButton.Visible = false;
            continueButton.Visible = false;
            continue2.Visible = true;
        }

        private void radioButton8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("תשובה אינה נכונה\nהתשובה הנכונה היא ב");
            label15.Visible = true;
            radioButton7.Enabled = false;
            radioButton8.Enabled = false;
            radioButton5.Enabled = false;
            radioButton6.Enabled = false;
            continueButton.Visible = false;
            continue2.Visible = true;
        }

        private void continue2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("הנקודות המצוברות :  " + grade);
            Q2.Hide();
            Q3.Show();
            Q3.BringToFront();
            timerQ3.Enabled = true;
            timeLeftQ3 = 60;
            timerQ3.Start();
            continue2.Visible = false;
            continue3.Visible = true;
            
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DoDragDrop(sender, DragDropEffects.Move);
            }
        }


        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DoDragDrop(sender, DragDropEffects.Move);
            }
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                DoDragDrop(sender, DragDropEffects.Move);
            }
        }

        private void label20_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void label19_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void label18_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void label20_DragDrop(object sender, DragEventArgs e)
        {
            Label targetLabel = (Label)sender;
            PictureBox draggedPictureBox = (PictureBox)e.Data.GetData(typeof(PictureBox));

            if (draggedPictureBox != null && draggedPictureBox.Tag != null && targetLabel.Tag != null && draggedPictureBox.Tag.ToString() == targetLabel.Tag.ToString())
            {
                correctAnswers++;
                grade += 15;

                targetLabel.BackColor = Color.LightGreen;
                draggedPictureBox.DoDragDrop(draggedPictureBox, DragDropEffects.None);
                targetLabel.AllowDrop = false;
            }
            else if (draggedPictureBox != null)
            {
                targetLabel.BackColor = Color.LightCoral;
            }
        }

        private void label19_DragDrop(object sender, DragEventArgs e)
        {
            Label targetLabel = (Label)sender;
            PictureBox draggedPictureBox = (PictureBox)e.Data.GetData(typeof(PictureBox));

            if (draggedPictureBox != null && draggedPictureBox.Tag != null && targetLabel.Tag != null && draggedPictureBox.Tag.ToString() == targetLabel.Tag.ToString())
            {
                correctAnswers++;
                grade += 15;

                targetLabel.BackColor = Color.LightGreen;
                draggedPictureBox.DoDragDrop(draggedPictureBox, DragDropEffects.None);
                targetLabel.AllowDrop = false;
            }
            else if (draggedPictureBox != null)
            {
                targetLabel.BackColor = Color.LightCoral;
            }
        }

        private void label18_DragDrop(object sender, DragEventArgs e)
        {
            Label targetLabel = (Label)sender;
            PictureBox draggedPictureBox = (PictureBox)e.Data.GetData(typeof(PictureBox));

            if (draggedPictureBox != null && draggedPictureBox.Tag != null && targetLabel.Tag != null && draggedPictureBox.Tag.ToString() == targetLabel.Tag.ToString())
            {
                correctAnswers++;
                grade += 15;

                targetLabel.BackColor = Color.LightGreen;
                draggedPictureBox.DoDragDrop(draggedPictureBox, DragDropEffects.None);
                targetLabel.AllowDrop = false;
            }
            else if (draggedPictureBox != null)
            {
                targetLabel.BackColor = Color.LightCoral;
            }
        }

        private void continue3_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("הנקודות המצוברות :  " + grade);
            Q3.Hide();
            Q4.Show();
            Q4.BringToFront();
            continue3.Visible = false;
            final.Visible = true;
            timerQ4.Enabled = true;
            timeLeftQ4 = 60;
            timerQ4.Start();
        }

        private void checkButton1_Click(object sender, EventArgs e)
        {
            string answer1 = textBox1.Text.Trim();
            string correctAnswer1 = "משולש";
            if (answer1 != correctAnswer1)
            {
                MessageBox.Show("תשובה לא נכונה");
                label31.Visible = true;
                textBox1.Enabled = false;
            }
            else
            {
                MessageBox.Show("תשובה נכונה");
                label34.Visible = true;
                textBox1.Enabled = false;
                correctAnswers++;
                grade += 5;

            }
        }

        private void checkButton2_Click(object sender, EventArgs e)
        {
            string answer2 = textBox2.Text.Trim();
            string correctAnswer2 = "מעוין";
            if (answer2 != correctAnswer2)
            {
                MessageBox.Show("תשובה לא נכונה");
                label30.Visible = true;
                textBox2.Enabled = false;
            }
            else
            {
                MessageBox.Show("תשובה נכונה");
                label33.Visible = true;
                textBox2.Enabled = false;
                correctAnswers++;
                grade += 5;
            }
        }

        private void checkButton3_Click(object sender, EventArgs e)
        {
            string answer3 = textBox3.Text.Trim();
            string correctAnswer3 = "טרפז";
            if (answer3 != correctAnswer3)
            {
                MessageBox.Show("תשובה לא נכונה");
                label29.Visible = true;
                textBox3.Enabled = false;
            }
            else
            {
                MessageBox.Show("תשובה נכונה");
                label32.Visible = true;
                textBox3.Enabled = false;
                correctAnswers++;
                grade += 5;
            }
        }

        private void final_Click(object sender, EventArgs e)
        {
            if (grade == 100)
            {
                MessageBox.Show("כל הכבוד, צברת 100 נקודות "+ correctAnswers +" תשובות נכונות " + "\n אתה אלוף בצורות גיאומטריות");
            }
            else if (grade >= 80)
            {
                MessageBox.Show("כל הכבוד, צברת " + grade + " נקודות" + correctAnswers + " תשובות נכונות " + "\n אך עליך להתאמן בחלק הלימודי");
            }
            else if (grade >= 60)
            {
                MessageBox.Show("צברת " + grade + " נקודות" + correctAnswers + " תשובות נכונות " +"\n אך עליך להתאמן בחלק הלימודי");
            }
            else
            {
                MessageBox.Show("נראה שצריך לחזור על החומר, צברת " + grade + " נקודות" + correctAnswers + " תשובות נכונות ");
            }
            Application.Exit();
        }


        private void timerQ1_Tick(object sender, EventArgs e)
        {
            if (timeLeftQ1 > 0)
            {
                timeLeftQ1--;
                labelTimeQ1.Text = "הזמן שנותר : " + timeLeftQ1.ToString() + " שנייה ";
            }
            else
            {
                timerQ1.Stop();
                MessageBox.Show("הזמן נגמר");
                Q1.Hide();
                Q2.Show();
                Q2.BringToFront();
            }
        }

        private void timerQ2_Tick(object sender, EventArgs e)
        {
            if (timeLeftQ2 > 0)
            {
                timeLeftQ2--;
                labelTimeQ2.Text = "הזמן שנותר : " + timeLeftQ2.ToString() + " שנייה ";
            }
            else
            {
                timerQ2.Stop();
                MessageBox.Show("הזמן נגמר");
                Q2.Hide();
                Q3.Show();
                Q3.BringToFront();
            }
        }

        private void timerQ3_Tick(object sender, EventArgs e)
        {
            if (timeLeftQ3 > 0)
            {
                timeLeftQ3--;
                labelTimeQ3.Text = "הזמן שנותר : " + timeLeftQ3.ToString() + " שנייה ";
            }
            else
            {
                timerQ3.Stop();
                MessageBox.Show("הזמן נגמר");
                Q3.Hide();
                Q4.Show();
                Q4.BringToFront();
            }
        }

        private void timerQ4_Tick(object sender, EventArgs e)
        {
            if (timeLeftQ4 > 0)
            {
                timeLeftQ4--;
                labelTimeQ4.Text = "הזמן שנותר : " + timeLeftQ4.ToString() + " שנייה ";
            }
            else
            {
                timerQ4.Stop();
                MessageBox.Show("הזמן נגמר");
                Q4.Hide();
                final.Show();
                final.BringToFront();
            }
        }
    }
}

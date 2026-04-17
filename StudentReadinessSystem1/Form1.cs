using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentReadinessSystem1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtName.Text == "")
                    throw new Exception("Name cannot be empty!");

                int score = CalculateScore();
                string status = GetStatus(score);

                MessageBox.Show(
                    "Student: " + txtName.Text +
                    "\nScore: " + score +
                    "\nStatus: " + status,
                    "Readiness Result",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

              
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        void ResetForm()
        {
            // Clear name
            txtName.Clear();

            // Reset all radio buttons
            rbQ1Yes.Checked = false;
            rbQ1No.Checked = false;

            rbQ2Yes.Checked = false;
            rbQ2No.Checked = false;

            rbQ3Yes.Checked = false;
            rbQ3No.Checked = false;

            rbQ4Yes.Checked = false;
            rbQ4No.Checked = false;

            rbQ5Yes.Checked = false;
            rbQ5No.Checked = false;

            rbQ6Yes.Checked = false;
            rbQ6No.Checked = false;

            rbQ7Yes.Checked = false;
            rbQ7No.Checked = false;

            rbQ8Yes.Checked = false;
            rbQ8No.Checked = false;

            // Reset result label
            lblResult.Text = "";
        }

        bool AllQuestionsAnswered()
        {
            return (rbQ1Yes.Checked || rbQ1No.Checked) &&
                   (rbQ2Yes.Checked || rbQ2No.Checked) &&
                   (rbQ3Yes.Checked || rbQ3No.Checked) &&
                   (rbQ4Yes.Checked || rbQ4No.Checked) &&
                   (rbQ5Yes.Checked || rbQ5No.Checked) &&
                   (rbQ6Yes.Checked || rbQ6No.Checked) &&
                   (rbQ7Yes.Checked || rbQ7No.Checked) &&
                   (rbQ8Yes.Checked || rbQ8No.Checked);

        }

        // METHOD 1: Calculate Score
        int CalculateScore()
        {
            int score = 0;

            if (rbQ1Yes.Checked) score += 20;
            if (rbQ2Yes.Checked) score += 10;
            if (rbQ3Yes.Checked) score += 10;
            if (rbQ4Yes.Checked) score += 10;
            if (rbQ5Yes.Checked) score += 10;
            if (rbQ6Yes.Checked) score += 10;
            if (rbQ7Yes.Checked) score += 10;
            if (rbQ8Yes.Checked) score += 20;

            return score;
        }

       

        // METHOD 2: Get Status
        string GetStatus(int score)
        {
            if (score >= 80)
                return "Ready";
            else if (score >= 50)
                return "Almost Ready";
            else
                return "Not Ready";
        }

        // METHOD OVERLOADING 
        string GetStatus(double score)
        {
            return "Score entered: " + score;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void rbQ4No_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

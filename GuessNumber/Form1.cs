using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuessNumber
{
    public partial class Form1 : Form
    {
        private int secretNumber;
        private int minValue;
        private int maxValue;
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();

            // Setup
            textBox1.Text = "1";
            textBox2.Text = "100";
            textBox3.Text = "1";
            numericUpDown1.Value = 100;

            trackBar1.Minimum = 1;
            trackBar1.Maximum = 100;
            trackBar2.Minimum = 1;
            trackBar2.Maximum = 100;
            trackBar3.Minimum = 1;
            trackBar3.Maximum = 100;

            label1.Text = "Click START to begin!";
            label1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // GUESS button
            int guess = (int)trackBar3.Value;
            textBox3.Text = guess.ToString();

            if (guess < secretNumber)
            {
                label1.Text = "Too low! Try a higher number.";
                label1.ForeColor = Color.Red;
            }
            else if (guess > secretNumber)
            {
                label1.Text = "Too high! Try a lower number.";
                label1.ForeColor = Color.Red;
            }
            else
            {
                label1.Text = "🎉 Correct! You guessed it!";
                label1.ForeColor = Color.Blue;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // START button
            minValue = int.Parse(textBox1.Text);
            maxValue = int.Parse(textBox2.Text);

            trackBar1.Value = minValue;
            trackBar2.Value = maxValue;
            trackBar3.Value = minValue;

            numericUpDown1.Value = maxValue;

            secretNumber = random.Next(minValue, maxValue + 1);

            label1.Text = "Game started! Make your guess.";
            label1.ForeColor = Color.Black;

            button2.Enabled = true;
            button3.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // NEW button
            textBox1.Text = "1";
            textBox2.Text = "100";
            textBox3.Text = "1";
            numericUpDown1.Value = 100;

            trackBar1.Value = 1;
            trackBar2.Value = 100;
            trackBar3.Value = 1;

            label1.Text = "Click START to begin a new game!";
            label1.ForeColor = Color.Black;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // When user moves the minimum trackbar, update the textbox
            textBox1.Text = trackBar1.Value.ToString();

            // Also ensure trackBar3 (guess) can't go below the minimum
            if (trackBar3.Value < trackBar1.Value)
                trackBar3.Value = trackBar1.Value;

            trackBar3.Minimum = trackBar1.Value;
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            textBox3.Text = trackBar3.Value.ToString();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            // Update the Maximum textbox when user moves the second TrackBar
            textBox2.Text = trackBar2.Value.ToString();

            // Keep the Guess TrackBar range valid
            if (trackBar3.Value > trackBar2.Value)
                trackBar3.Value = trackBar2.Value;

            // Update Guess TrackBar maximum range dynamically
            trackBar3.Maximum = trackBar2.Value;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

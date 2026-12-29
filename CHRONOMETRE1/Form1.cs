using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace CHRONOMETRE1
{
    public partial class Form1 : Form
    {
        private Stopwatch stopwatch = new Stopwatch();
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 50;
            btnPause.Enabled = false;
            lblTime.Text = "00:00:000";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            stopwatch.Start();
            timer1.Start();
            btnStart.Enabled = false;
            btnPause.Enabled = true;
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            stopwatch.Stop();
            timer1.Stop();
            btnStart.Enabled = true;
            btnPause.Enabled = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            stopwatch.Reset();
            timer1.Stop();
            lblTime.Text = "00:00:000";
            btnStart.Enabled = true;
            btnPause.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan t = stopwatch.Elapsed;
            lblTime.Text = String.Format("{0:00}:{1:00}:{2:000}",
                t.Minutes, t.Seconds, t.Milliseconds);
        }
    }

}


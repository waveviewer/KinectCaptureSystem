using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VR3DConsole
{
    public partial class DelayInfoForm : Form
    {
        int delaytimes = 0;
        public DelayInfoForm(int delaytimes)
        {
            InitializeComponent();
            this.delaytimes = delaytimes;
            labeltimes.Text = delaytimes.ToString("D2");
        }

        private void timerAllDelay_Tick(object sender, EventArgs e)
        {
            delaytimes--;
            labeltimes.Text = delaytimes.ToString("D2");
            if (delaytimes <= 0)
            {
                timerAllDelay.Stop();
                this.Close();
            }
            
        }

        private void DelayInfoForm_Load(object sender, EventArgs e)
        {
            timerAllDelay.Start();
        }
    }
}

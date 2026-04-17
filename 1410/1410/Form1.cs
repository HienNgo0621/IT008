using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1410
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

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPress_Label.Text = "You press: " + e.KeyChar;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            string altstatus = (e.Alt) ? "Yes" : "No";
            string ctrlstatus = (e.Control) ? "Yes" : "No";
            string shiftstatus = (e.Shift) ? "Yes" : "No";
            MoreInfo_Label.Text = $"Alt: {altstatus}\n Ctrl: {ctrlstatus}\n Shift: {shiftstatus}\n Keycode: {e.KeyCode}\n Key Data: ";

        }
    }
}

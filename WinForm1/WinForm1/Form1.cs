using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Text = "Hello, World!";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bạn vừa bấm vào hình ảnh!");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            button1.Text = "Hello, World!";
            button1.Font.Size.Equals(56);
            button1.Font.Italic.Equals(true);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;

            if (chk.Checked)
            {
                MessageBox.Show("Bạn đã chọn: " + chk.Text);
            }
            else
            {
                MessageBox.Show("Bạn đã bỏ chọn: " + chk.Text);
            }
        }
    }
}

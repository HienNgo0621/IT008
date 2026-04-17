using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2110
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // Gọi hàm vẽ gốc

            Graphics g = e.Graphics;

            // --- Vẽ hình vuông (khung) ---
            Pen pen = new Pen(Color.Black, 2); // Bút màu đỏ, độ dày 2px
            g.DrawRectangle(pen, 10, 10, 50, 50); // Vẽ hình vuông từ (10,10) kích thước 50x50

            // --- Vẽ đường thẳng
            g.DrawLine(pen, 0, 400, 2000, 400); // Vẽ đường thẳng từ (70,10) đến (120,60)
        }


            private void button1_Click(object sender, EventArgs e)
        {
            Graphics g = this.CreateGraphics();
            Pen pen = new Pen(Color.Blue, 2);
            g.DrawLine(pen, 70, 10, 0, 0); // Vẽ đường thẳng từ (70,10) đến (120,60)
            g.Dispose();
        }
        }
}

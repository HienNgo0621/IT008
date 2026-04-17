using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1111
{
    public partial class Form1 : Form
    {
        private int angle = 2;
        public Form1()
        {
            InitializeComponent();
            timer1 = new Timer();
            timer1.Interval = 100; // mỗi 0.1 giây quay một chút
            timer1.Tick += timer1_Tick;
            timer1.Start();

            // Đảm bảo form tự vẽ
            this.Paint += Form1_Paint_1;
        }

        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            /*Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(ClientRectangle.Width / 2, ClientRectangle.Height / 2);
            g.RotateTransform(angle);
            g.FillRectangle(Brushes.Blue, -50, -50, 100, 100);*/

            //Tam dong ho
            int centerX = ClientRectangle.Width / 2;
            int centerY = ClientRectangle.Height / 2;
            int radius = 100;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(ClientRectangle.Width / 2, ClientRectangle.Height / 2);

            // Vẽ vòng tròn đồng hồ
            g.DrawEllipse(Pens.Black, centerX - radius, centerY - radius, radius * 2, radius * 2);
            g.FillEllipse(Brushes.Red, centerX - 4, centerY - 4, 8, 8);

            //Ve mat dong ho
            double rad = angle * Math.PI / 180; // chuyển độ sang radian
            int handLength = radius - 10;
            int x2 = centerX + (int)(handLength * Math.Cos(rad - Math.PI / 2));
            int y2 = centerY + (int)(handLength * Math.Sin(rad - Math.PI / 2));
            g.DrawLine(new Pen(Color.Red, 3), centerX, centerY, x2, y2);


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            angle += 2;
            Invalidate(); //goi de paint xay ra
        }
    }
}

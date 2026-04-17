using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2810
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
        }

       private void DrawStar(PaintEventArgs e)
        {
            System.Drawing.Point[] p = new System.Drawing.Point[10];
            p[0] = new Point(200, 100);
            p[1] = new Point(236, 163);
            p[2] = new Point(295, 169);
            p[3] = new Point(250, 209);
            p[4] = new Point(259, 269);
            p[5] = new Point(200, 245);
            p[6] = new Point(141, 269);
            p[7] = new Point(150, 209);
            p[8] = new Point(105, 169);
            p[9] = new Point(164, 163);
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddPolygon(p);

            System.Drawing.Region r = new System.Drawing.Region(gp);
            Graphics gr = e.Graphics;
            gr.FillRegion(Brushes.Gold, r);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawStar(e);
        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}

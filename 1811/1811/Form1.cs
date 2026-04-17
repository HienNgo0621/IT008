using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1811
{
    public partial class mainForm : Form
    {
        int soBanh = 3;
        int r;
        int cx, cy;
        int soClick;
        public mainForm()
        {
            InitializeComponent();
        }

        private void mainForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Random rnd = new Random();
            //Ve n banh xanh
            for (int i = 0; i < soBanh; i++)
            {
                int x = rnd.Next(r, ClientSize.Width - r + 1);
                int y = rnd.Next(r, ClientSize.Height - r + 1);
                g.FillEllipse(Brushes.Blue, x-r, y-r, 2 * r, 2 * r);
            }

            //Ve banh do
            cx = rnd.Next(r, ClientSize.Width - r + 1);
            cy = rnd.Next(r, ClientSize.Height - r + 1);
            g.FillEllipse(Brushes.Red, cx - r, cy - r, 2 * r, 2 * r);

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            soBanh++;
            if (soBanh > 15)
            {
                timer1.Enabled = false;
                MessageBox.Show("So lan click trung banh do: " + soClick.ToString());
                return;
            }
            Invalidate();
        }

        private void mainForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (Math.Sqrt((e.X-cx)*(e.X-cx) + (e.Y-cy)*(e.Y-cy)) <= r)
            {
                soClick++;
            }
        }

        private void mainForm_Load(object sender, EventArgs e)
        {
            r = ClientSize.Height / 16;
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomBorder
{
    public partial class Form1 : Form
    {
        bool drag = false;
        Point startPoint = new Point(0, 0);
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.BackColor = Color.Red;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void btnMinimaizeWindow_MouseEnter(object sender, EventArgs e)
        {
            btnMinimaizeWindow.BackColor = Color.RoyalBlue;
        }

        private void btnMinimaizeWindow_MouseLeave(object sender, EventArgs e)
        {
            btnMinimaizeWindow.BackColor = Color.FromArgb(64, 64, 64);
        }

        private void btnMinimaizeWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if(drag)
            {
                Point p = PointToScreen(e.Location);
                this.Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y);

            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

        private void label_MouseEnter(object sender, EventArgs e)
        {
            this.label.ForeColor = Color.RoyalBlue;
        }

        private void label_MouseLeave(object sender, EventArgs e)
        {
            this.label.ForeColor = Color.White;
        }

        private void pictBox_MouseEnter(object sender, EventArgs e)
        {
            panelMenu.Visible = true;
            this.panelMenu.Focus();
        }

        private void pictBox_MouseLeave(object sender, EventArgs e)
        {
           // panelMenu.Visible = false;
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            this.button1.ForeColor = Color.White;
            button1.Font.Size.ToString()=;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.FromArgb(192, 255, 255);

        }
    }
}

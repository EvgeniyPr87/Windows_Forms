using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;

namespace Clock
{
    public partial class ChooseFont : Form
    {
       new public Font Font { get; set; }
        public ChooseFont()
        {
            InitializeComponent();
        }
        void LoadFonts()
        {
           
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.Font = labelExample.Font;
        }
    }
}

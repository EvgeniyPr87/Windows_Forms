using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonReestr_Click(object sender, EventArgs e)
        {
          //using (RegistryKey key= Registry.CurrentUser.CreateSubKey(@"Software\Наша программа"))
          // {
          //      key.SetValue("Параметр_1", 23);
          //  key.SetValue("Параметр_2", 23);
          //  key.SetValue("Параметр_3", 23);
          //  key.DeleteValue("Параметр_2");
          // label.Text = key.GetValue("Параметр_1").ToString();
          //  //key.DeleteSubKeyTree("Наша программа");
          //  }
          using (RegistryKey key=Registry.CurrentUser.OpenSubKey(@"Software\Наша программа"))
            {
                if(key!=null)
                {
                    if(key.GetValue("Параметр")!=null)
                    {
                        label.Text = key.GetValue("Параметр").ToString();
                    }
                }
            }
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Наша программа"))
                label.Text = key?.GetValue("Параметр")?.ToString();
        }
    }
}

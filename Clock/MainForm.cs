using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;


namespace Clock
{
    public partial class MainForm : Form
    {
        ///////////////////////////////////////////////////
        // string path = Environment.
        //       GetFolderPath(Environment.SpecialFolder.ApplicationData)
        //      +@"\LOGTEST";

        //string filePath = Environment.
        //       GetFolderPath(Environment.SpecialFolder.ApplicationData)
        //       + @"\LOGTEST"+@"\log.t";
        string path = @"C:\Users\ypron\source\repos\WindowsForms\Clock";
        string filePath = @"C:\Users\ypron\source\repos\WindowsForms\Clock" +
            @"\log.t";
        ///////////////////////////////////////////////////

        ColorDialog backgroundDialog;
    ColorDialog foregroundDialog;
    ChooseFont fontDialog;
        AlarmsForm alarms;
  
        public MainForm()
        {
            InitializeComponent();
            SetVisibiliti(false);
            backgroundDialog = new ColorDialog();
            foregroundDialog = new ColorDialog();
            fontDialog = new ChooseFont();
            alarms = new AlarmsForm(this);
           
            this.Location = new Point
                (
                Screen.PrimaryScreen.Bounds.Width - this.labelTime.Width - 150,
               50
                );
            ///////////////////////////////////////////////
            if(!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                using(File.Create(filePath));
            }
            else
            {
                if(!File.Exists(filePath))
                {
                    using (File.Create(filePath)) ;
                }
            }
            ////////////////////////////////////////////
            //AllocConsole();
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            labelTime.Text = DateTime.Now.ToString
                (
                "hh:mm:ss tt",
                System.Globalization.CultureInfo.InvariantCulture
                );          //12-часовой формат

            // labelTime.Text = DateTime.Now.ToString("HH:mm:ss");//24-часово
            // 
            if (checkBoxShowDate.Checked)
                labelTime.Text += $"\n{DateTime.Now.ToString("yyyy.MM.dd")}";
            if (checkBoxShowWeekday.Checked)
                labelTime.Text += $"\n{DateTime.Now.DayOfWeek}";
            notifyIcon.Text = labelTime.Text;
        
        }

        void SetVisibiliti(bool visible)
        {
            checkBoxShowDate.Visible = visible;
            checkBoxShowWeekday.Visible = visible;
            buttonHideControls.Visible = visible;
            this.FormBorderStyle = visible ? FormBorderStyle.FixedToolWindow : FormBorderStyle.None;
            this.TransparencyKey = visible ? Color.Empty : this.BackColor;
            this.ShowInTaskbar = visible;
        }
        ////////////////////////////////////////////
       


        ////////////////////////////////////////////


        private void buttonHideControls_Click(object sender, EventArgs e)
        {
            SetVisibiliti(tsmiShowControls.Checked = false);
        }

        private void labelTime_DoubleClick(object sender, EventArgs e)
        {
            SetVisibiliti(tsmiShowControls.Checked = true);
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.TopMost = false;
        }

        private void tsmiQuit_Click(object sender, EventArgs e) => this.Close();

        private void tsmiTopmost_Click(object sender, EventArgs e) =>
            this.TopMost = tsmiTopmost.Checked;

        private void tsmiShowDate_Click(object sender, EventArgs e) =>
            checkBoxShowDate.Checked = tsmiShowDate.Checked;

        private void checkBoxShowDate_CheckedChanged(object sender, EventArgs e) =>
            tsmiShowDate.Checked = checkBoxShowDate.Checked;

        private void tsmiShowWeekday_Click(object sender, EventArgs e) =>
            checkBoxShowWeekday.Checked = tsmiShowWeekday.Checked;

        private void checkBoxShowWeekday_CheckedChanged(object sender, EventArgs e) =>
            tsmiShowWeekday.Checked = (sender as CheckBox).Checked;

        private void tsmiShowControls_Click(object sender, EventArgs e) =>
            SetVisibiliti(tsmiShowControls.Checked);

        private void tsmiForegroundColor_Click(object sender, EventArgs e)
        {
            if (foregroundDialog.ShowDialog() == DialogResult.OK)
                labelTime.ForeColor = foregroundDialog.Color;
        }
        private void tsmiBackgroundColor_Click(object sender, EventArgs e)
        {
            if (backgroundDialog.ShowDialog() == DialogResult.OK)
                labelTime.BackColor = backgroundDialog.Color;
        }
        private void tsmiChooseFont_Click(object sender, EventArgs e)
        {
            if (fontDialog.ShowDialog() == DialogResult.OK)
                labelTime.Font = fontDialog.Font;
        }
      

        [DllImport("kernel32.dll")]
        public static extern bool AllocConsole();
        [DllImport("kernel32.dll")]
        public static extern bool FreeConsole();
        private void tsmiShowConsole_CheckedChanged(object sender, EventArgs e)
        {
            bool console = (sender as ToolStripMenuItem).Checked ? AllocConsole() : FreeConsole();
        }

        private void tsmiAlarrms_Click(object sender, EventArgs e)
        {
            alarms.ShowDialog();
        }

        private void tsmiAutostart_CheckedChanged(object sender, EventArgs e)
        {
            RegistryKey registry = Registry.CurrentUser.OpenSubKey("\\Software\\Microsoft\\Windows\\CurrentVersion\\Run",true);
            if (tsmiAutostart.Checked) registry.SetValue("clock SPU_411", Application.ExecutablePath);
            else registry.DeleteValue("clock SPU_411", false);
            registry.Dispose();
        }
    }
}

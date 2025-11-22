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

namespace Clock
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            BackColor=Properties.Settings.Default.BackColor;
            ForeColor=Properties.Settings.Default.ForeColor;
            bool needRunOnStartup = Properties.Settings.Default.needRunOnStartup;
            tsmiAutostart.Checked = needRunOnStartup;

            SetWindowPosition();
            SetVisibiliti(false);
        }

        private void SetWindowPosition()
        {
            Screen primaryScreen = Screen.PrimaryScreen;
            if(primaryScreen==null) return;
            Rectangle screenBounds = primaryScreen.Bounds;
            int width = this.Width;
            int hight = this.Height;
            int posX = screenBounds.Width - width;
            int posY =0;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(posY, posY);
 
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
        }

        void SetVisibiliti(bool visible)
        {
            checkBoxShowDate.Visible = visible;
            checkBoxShowWeekday.Visible = visible;
            buttonHideControls.Visible = visible;
            this.FormBorderStyle = visible? FormBorderStyle.FixedToolWindow: FormBorderStyle.None;
            this.TransparencyKey = visible ? Color.Empty:this.BackColor;
            this.ShowInTaskbar = visible;
        }
        private void buttonHideControls_Click(object sender, EventArgs e)
        {
            SetVisibiliti(tsmiShowControls.Checked=false);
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
            if (tsmiForegroundColor.Checked)

                colorDialog.Color = labelTime.ForeColor;

            colorDialog.AllowFullOpen = true;
            colorDialog.AnyColor = true;
            DialogResult result = colorDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                labelTime.ForeColor = colorDialog.Color;
                checkBoxShowDate.ForeColor = colorDialog.Color;
                checkBoxShowWeekday.ForeColor = colorDialog.Color;
                buttonHideControls.ForeColor = colorDialog.Color;

            }
        }

        private void tsmiBackgroundColor_Click(object sender, EventArgs e)
        {
            if(colorDialog.ShowDialog()==DialogResult.OK)
            {
                labelTime.BackColor = colorDialog.Color;
                buttonHideControls.BackColor = colorDialog.Color;
            }
        }

        private void tsmiChooseFont_Click(object sender, EventArgs e)
        {
            if(fontDialog.ShowDialog()==DialogResult.OK)
            {
                labelTime.Font = fontDialog.Font;
            }
        }

        private void RunOnWindowsStartup()
        {
            string startupPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
            string startupName = "Clock";

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(startupPath, true))
            {
                if (key == null) return;
                string executablePath = Application.ExecutablePath;
                key.SetValue(startupName, executablePath);
                Properties.Settings.Default.needRunOnStartup = true;
                Properties.Settings.Default.Save();
            }
        }
        private void RemoveWindowsStartup()
        {
            string startupPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
            string startupName = "Clock";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(startupPath, true))
            {
                    if(key.GetValue(startupName)!=null)
                    {
                        key.DeleteValue(startupName);
                        Properties.Settings.Default.needRunOnStartup = false;
                        Properties.Settings.Default.Save();
                    }
                    else
                    {
                        Properties.Settings.Default.needRunOnStartup = false;
                        Properties.Settings.Default.Save();
                    }
            }
        }

        private void tsmiAutostart_Click(object sender, EventArgs e)
        {
            //RunOnWindowsStartup();
            tsmiAutostart.Checked = !tsmiAutostart.Checked;
            if (tsmiAutostart.Checked) RunOnWindowsStartup();
            else RemoveWindowsStartup();
        }
    
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Properties.Settings.Default.BackColor = this.BackColor;
            Properties.Settings.Default.ForeColor = this.ForeColor;
            Properties.Settings.Default.Save();
   
            base.OnFormClosed(e);
        }
        }
    }


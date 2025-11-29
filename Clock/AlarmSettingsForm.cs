using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clock
{
    public partial class AlarmSettingsForm : Form
    {
        private List<Alarm> alarms = new List<Alarm>();
        private SoundPlayer defaultSoundPlayer;
        private const string DefaultAlarmSound = "alarm.wav";
        private bool alarmSoundPlayer = false;
        public DateTime SelectedAlarmTime { get; private set; }
       

        private string soundPath;
        
        public AlarmSettingsForm()
        {
            InitializeComponent();
            
        }
            
        private void labelHours_Click(object sender, EventArgs e)
        {

           
        }
            
        private void buttonHourPlus_Click(object sender, EventArgs e)
        {
            int countHours = 0;
                countHours = Convert.ToInt32(labelHours.Text);
                countHours++;
            if (countHours > 12)
                countHours = 0;
            labelHours.Text = countHours.ToString("D2");
           
            UpdateAlarmDisplay();
        }


        private void buttonMinutePlus_Click(object sender, EventArgs e)
        {
            int countMinutes = 0;
            countMinutes = Convert.ToInt32(labelMinutes.Text);
            countMinutes++;
            if (countMinutes > 59)
                countMinutes = 0;
            labelMinutes.Text = countMinutes.ToString("D2");

            UpdateAlarmDisplay();
        }
           

        private void buttonHourMinus_Click(object sender, EventArgs e)
        {
            int countHours = 0;
            countHours = Convert.ToInt32(labelHours.Text);
            countHours--;
            if (countHours < 0)
                countHours = 12;
            labelHours.Text = countHours.ToString("D2");

            UpdateAlarmDisplay();
        }

        private void buttonMinuteMinus_Click(object sender, EventArgs e)
        {
            int countMinutes = 0;
            countMinutes = Convert.ToInt32(labelMinutes.Text);
            countMinutes--;
            if (countMinutes<0 )
                countMinutes = 59;
            labelMinutes.Text = countMinutes.ToString("D2");

            UpdateAlarmDisplay();
        }


       
       private void UpdateAlarmDisplay()
        {
            string AmPm = checkBoxPm.Checked ? "PM" : "AM";
            string hoursText = labelHours.Text;
            string minutesText = labelMinutes.Text;

            labelTimeTrigger.Text = $"{hoursText}:{minutesText} {AmPm}";
                         
        }

        private void checkBoxAm_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAlarmDisplay();
        }
        
        private void buttonOK_Click(object sender, EventArgs e)
        {
            System.DateTime finalTriggerDataTime;
            string timeString = labelTimeTrigger.Text;
            DateTime parsedTime;

            if (DateTime.TryParseExact
                (
                timeString, "hh:mm tt",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out parsedTime
                )) { }
            else if (DateTime.TryParseExact
                (
                timeString, "HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out parsedTime)) { }
            else
            {
                MessageBox.Show 
                    (
                    "Установите время корректно.", "Ошибка ввода", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error
                    );
                return;
            }
            DateTime now = DateTime.Now;
            finalTriggerDataTime = new DateTime
                (now.Year, now.Month, now.Day,
                parsedTime.Hour, parsedTime.Minute, parsedTime.Second
                );
            if (finalTriggerDataTime <= now)
                finalTriggerDataTime = finalTriggerDataTime.AddDays(1);

           

            Alarm newAlarm = new Alarm(finalTriggerDataTime, soundPath);

            alarms.Add(newAlarm);
           // UpdateAlarmList();

            this.DialogResult = DialogResult.OK;
            this.Close();

        }
        
        
    }
}

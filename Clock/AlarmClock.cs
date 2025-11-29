using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clock
{
    public partial class AlarmClock : Form
    {

        private List<Alarm> alarms = new List<Alarm>();
        private SoundPlayer defaultSoundPlayer;
        private const string DefaultAlarmSound = "alarm.wav";
        private bool alarmSoundPlayer = false;
        public DateTime SelectedAlarmTime { get; private set; }
        public AlarmClock()


        {
            InitializeComponent();

            dtpNewAlarm.Format = DateTimePickerFormat.Time;
            dtpNewAlarm.ShowUpDown = true;
            dtpNewAlarm.Value = System.DateTime.Now;

            if (File.Exists(DefaultAlarmSound))
            {
                defaultSoundPlayer = new SoundPlayer(DefaultAlarmSound);
                labelStatus.Text = $"Мелодия будильника";
            }

            else labelStatus.Text = $"Мелодия не найдена";

            listBoxAlarm.SelectionMode = SelectionMode.One;
            listBoxAlarm.DoubleClick += ListBoxAlarm_DoubleClick;
        }

        private void ListBoxAlarm_DoubleClick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void buttonCreateAlarm_Click(object sender, EventArgs e)
        {
           

            AlarmSettingsForm settingsForm = new AlarmSettingsForm();
            DialogResult result = settingsForm.ShowDialog();
            if (result == DialogResult.OK) ;
               //System.DateTime triggerDateTime=settingsForm.

                
        }

        private void buttonTurnOff_DoubleClick(object sender, EventArgs e)
        {
            if(listBoxAlarm.SelectedIndex!=-1)
            {
                Guid selectedAlarmId = ((Alarm)listBoxAlarm.SelectedItem).Id;
                Alarm alarmToDisable = alarms.Find(a => a.Id == selectedAlarmId);
                
                if(alarmToDisable!=null)
                {
                    alarmToDisable.IsActive = false;
                    alarmToDisable.StopSound();
                    UpdateAlarmList();
                }
            }
        }
        public void UpdateAlarmList()
        {
            Alarm selectedAlarm = listBoxAlarm.SelectedItem as Alarm;

            listBoxAlarm.Items.Clear();

            foreach (Alarm alarm in alarms)
            listBoxAlarm.Items.Add(alarm);

            if (selectedAlarm != null)
            {
            for(int i=0; i<listBoxAlarm.Items.Count;i++)
                {
                    if (((Alarm)listBoxAlarm.Items[i]).Id==selectedAlarm.Id)
                   {
                      listBoxAlarm.SelectedIndex = i;
                        break;
                  }
                }
           }
        }

        public void CheckAlarms()
        {
            System.DateTime currentTime = DateTime.Now;
            alarmSoundPlayer = false;
            
            foreach(Alarm alarm in alarms)
            {
                if(alarm.Trigger())
                {
                    if (!alarmSoundPlayer)
                        {
                        alarmSoundPlayer = true;
                        if (alarmSoundPlayer != null)
                            alarm.SoundPlayer.PlayLooping();
                        else MessageBox.Show($"Будильник!{alarm.ToString()}");
                    }

                }
            }

        }
    }
}

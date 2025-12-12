using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clock
{
    public partial class AlarmsForm : Form
    {
        Form parent;
        public AlarmsForm()
        {
            InitializeComponent();
           btnDelit.Enabled = false;

        }
       public AlarmsForm(Form parent):this()
        {
            this.parent = parent;
            this.StartPosition = FormStartPosition.Manual;
        }
         
        public void btnName_Click(object sender, EventArgs e)
        {
            AddAlarmForm alarmDialog = new AddAlarmForm(this);
            if(alarmDialog.ShowDialog()==DialogResult.OK)
                lbAlarmList.Items.Add(alarmDialog.Alarm);
        }

        private void AlarmsForm_Load(object sender, EventArgs e)
        {
            this.Location = new Point(parent.Location.X - 280, parent.Location.Y + 150);
            this.TopMost = true;
            this.TopMost = false;
        }

        private void btnDelit_Click(object sender, EventArgs e)
        {
          
            if (lbAlarmList.SelectedIndex != -1)
            {
                lbAlarmList.Items.RemoveAt(lbAlarmList.SelectedIndex);
                btnDelit.Enabled = (lbAlarmList.Items.Count > 0);
            }
        }
        private void lbAlarmList_SelectedIndexChanged(object sender, EventArgs e)=>
            btnDelit.Enabled = (lbAlarmList.SelectedIndex != -1);  
    }
}

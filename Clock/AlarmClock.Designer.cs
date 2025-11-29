namespace Clock
{
    partial class AlarmClock
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonTurnOff = new System.Windows.Forms.Button();
            this.buttonCreateAlarm = new System.Windows.Forms.Button();
            this.dtpNewAlarm = new System.Windows.Forms.DateTimePicker();
            this.listBoxAlarm = new System.Windows.Forms.ListBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonTurnOff
            // 
            this.buttonTurnOff.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonTurnOff.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTurnOff.Location = new System.Drawing.Point(35, 362);
            this.buttonTurnOff.Name = "buttonTurnOff";
            this.buttonTurnOff.Size = new System.Drawing.Size(390, 51);
            this.buttonTurnOff.TabIndex = 1;
            this.buttonTurnOff.Text = "Отключить";
            this.buttonTurnOff.UseVisualStyleBackColor = true;
            // 
            // buttonCreateAlarm
            // 
            this.buttonCreateAlarm.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonCreateAlarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCreateAlarm.Location = new System.Drawing.Point(35, 98);
            this.buttonCreateAlarm.Name = "buttonCreateAlarm";
            this.buttonCreateAlarm.Size = new System.Drawing.Size(390, 41);
            this.buttonCreateAlarm.TabIndex = 2;
            this.buttonCreateAlarm.Text = "Создать будильник";
            this.buttonCreateAlarm.UseVisualStyleBackColor = true;
            this.buttonCreateAlarm.Click += new System.EventHandler(this.buttonCreateAlarm_Click);
            // 
            // dtpNewAlarm
            // 
            this.dtpNewAlarm.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpNewAlarm.Location = new System.Drawing.Point(35, 46);
            this.dtpNewAlarm.MinDate = new System.DateTime(2025, 11, 29, 0, 0, 0, 0);
            this.dtpNewAlarm.Name = "dtpNewAlarm";
            this.dtpNewAlarm.Size = new System.Drawing.Size(390, 22);
            this.dtpNewAlarm.TabIndex = 3;
            // 
            // listBoxAlarm
            // 
            this.listBoxAlarm.FormattingEnabled = true;
            this.listBoxAlarm.ItemHeight = 16;
            this.listBoxAlarm.Location = new System.Drawing.Point(35, 220);
            this.listBoxAlarm.Name = "listBoxAlarm";
            this.listBoxAlarm.Size = new System.Drawing.Size(390, 84);
            this.listBoxAlarm.TabIndex = 4;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStatus.Location = new System.Drawing.Point(30, 164);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(52, 29);
            this.labelStatus.TabIndex = 5;
            this.labelStatus.Text = "Info";
            // 
            // AlarmClock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 473);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.listBoxAlarm);
            this.Controls.Add(this.dtpNewAlarm);
            this.Controls.Add(this.buttonCreateAlarm);
            this.Controls.Add(this.buttonTurnOff);
            this.Name = "AlarmClock";
            this.Text = "AlarmClock";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonTurnOff;
        private System.Windows.Forms.Button buttonCreateAlarm;
        private System.Windows.Forms.DateTimePicker dtpNewAlarm;
        private System.Windows.Forms.ListBox listBoxAlarm;
        private System.Windows.Forms.Label labelStatus;
    }
}
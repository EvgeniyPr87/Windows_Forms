namespace Clock
{
    partial class AddAlarmForm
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
            this.cbUseDate = new System.Windows.Forms.CheckBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.dtbTime = new System.Windows.Forms.DateTimePicker();
            this.cldWeekDay = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // cbUseDate
            // 
            this.cbUseDate.AutoSize = true;
            this.cbUseDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cbUseDate.Location = new System.Drawing.Point(13, 25);
            this.cbUseDate.Name = "cbUseDate";
            this.cbUseDate.Size = new System.Drawing.Size(301, 36);
            this.cbUseDate.TabIndex = 0;
            this.cbUseDate.Text = "На конкретную дату";
            this.cbUseDate.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "yyyy.MM.dd";
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(13, 78);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(198, 38);
            this.dtpDate.TabIndex = 1;
            // 
            // dtbTime
            // 
            this.dtbTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dtbTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtbTime.Location = new System.Drawing.Point(230, 78);
            this.dtbTime.Name = "dtbTime";
            this.dtbTime.Size = new System.Drawing.Size(180, 38);
            this.dtbTime.TabIndex = 2;
            // 
            // cldWeekDay
            // 
            this.cldWeekDay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cldWeekDay.CheckOnClick = true;
            this.cldWeekDay.ColumnWidth = 42;
            this.cldWeekDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cldWeekDay.FormattingEnabled = true;
            this.cldWeekDay.IntegralHeight = false;
            this.cldWeekDay.Items.AddRange(new object[] {
            "Пн",
            "Вт",
            "Ср",
            "Чт",
            "Пт",
            "Сб",
            "Вс"});
            this.cldWeekDay.Location = new System.Drawing.Point(13, 140);
            this.cldWeekDay.MultiColumn = true;
            this.cldWeekDay.Name = "cldWeekDay";
            this.cldWeekDay.Size = new System.Drawing.Size(397, 26);
            this.cldWeekDay.TabIndex = 3;
            // 
            // AddAlarmForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 397);
            this.Controls.Add(this.cldWeekDay);
            this.Controls.Add(this.dtbTime);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.cbUseDate);
            this.Name = "AddAlarmForm";
            this.Text = "AddAlarmForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbUseDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.DateTimePicker dtbTime;
        private System.Windows.Forms.CheckedListBox cldWeekDay;
    }
}
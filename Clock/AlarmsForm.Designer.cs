namespace Clock
{
    partial class AlarmsForm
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
            this.lbAlarmList = new System.Windows.Forms.ListBox();
            this.btnName = new System.Windows.Forms.Button();
            this.btnDelit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbAlarmList
            // 
            this.lbAlarmList.FormattingEnabled = true;
            this.lbAlarmList.ItemHeight = 16;
            this.lbAlarmList.Location = new System.Drawing.Point(28, 63);
            this.lbAlarmList.Name = "lbAlarmList";
            this.lbAlarmList.Size = new System.Drawing.Size(569, 356);
            this.lbAlarmList.TabIndex = 0;
            this.lbAlarmList.SelectedIndexChanged += new System.EventHandler(this.lbAlarmList_SelectedIndexChanged);
            // 
            // btnName
            // 
            this.btnName.Location = new System.Drawing.Point(633, 63);
            this.btnName.Name = "btnName";
            this.btnName.Size = new System.Drawing.Size(155, 46);
            this.btnName.TabIndex = 1;
            this.btnName.Text = "Добавить";
            this.btnName.UseVisualStyleBackColor = true;
            this.btnName.Click += new System.EventHandler(this.btnName_Click);
            // 
            // btnDelit
            // 
            this.btnDelit.Location = new System.Drawing.Point(633, 126);
            this.btnDelit.Name = "btnDelit";
            this.btnDelit.Size = new System.Drawing.Size(155, 46);
            this.btnDelit.TabIndex = 2;
            this.btnDelit.Text = "Удалить";
            this.btnDelit.UseVisualStyleBackColor = true;
            this.btnDelit.Click += new System.EventHandler(this.btnDelit_Click);
            // 
            // AlarmsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDelit);
            this.Controls.Add(this.btnName);
            this.Controls.Add(this.lbAlarmList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AlarmsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "AlarmsForm";
            this.Load += new System.EventHandler(this.AlarmsForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbAlarmList;
        private System.Windows.Forms.Button btnName;
        private System.Windows.Forms.Button btnDelit;
    }
}
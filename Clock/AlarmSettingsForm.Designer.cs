namespace Clock
{
    partial class AlarmSettingsForm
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
            this.buttonHourMinus = new System.Windows.Forms.Button();
            this.buttonHourPlus = new System.Windows.Forms.Button();
            this.labelHours = new System.Windows.Forms.Label();
            this.labelMinutes = new System.Windows.Forms.Label();
            this.buttonMinutePlus = new System.Windows.Forms.Button();
            this.buttonMinuteMinus = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labelTimeTrigger = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.checkBoxPm = new System.Windows.Forms.CheckBox();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // buttonHourMinus
            // 
            this.buttonHourMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonHourMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonHourMinus.Location = new System.Drawing.Point(186, 27);
            this.buttonHourMinus.Name = "buttonHourMinus";
            this.buttonHourMinus.Size = new System.Drawing.Size(43, 40);
            this.buttonHourMinus.TabIndex = 0;
            this.buttonHourMinus.Text = "-";
            this.buttonHourMinus.UseVisualStyleBackColor = false;
            this.buttonHourMinus.Click += new System.EventHandler(this.buttonHourMinus_Click);
            // 
            // buttonHourPlus
            // 
            this.buttonHourPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.buttonHourPlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonHourPlus.Location = new System.Drawing.Point(235, 27);
            this.buttonHourPlus.Name = "buttonHourPlus";
            this.buttonHourPlus.Size = new System.Drawing.Size(43, 40);
            this.buttonHourPlus.TabIndex = 1;
            this.buttonHourPlus.Text = "+";
            this.buttonHourPlus.UseVisualStyleBackColor = false;
            this.buttonHourPlus.Click += new System.EventHandler(this.buttonHourPlus_Click);
            // 
            // labelHours
            // 
            this.labelHours.AutoSize = true;
            this.labelHours.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelHours.Location = new System.Drawing.Point(105, 29);
            this.labelHours.Name = "labelHours";
            this.labelHours.Size = new System.Drawing.Size(51, 38);
            this.labelHours.TabIndex = 2;
            this.labelHours.Text = "00";
            this.labelHours.Click += new System.EventHandler(this.labelHours_Click);
            // 
            // labelMinutes
            // 
            this.labelMinutes.AutoSize = true;
            this.labelMinutes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelMinutes.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelMinutes.Location = new System.Drawing.Point(105, 90);
            this.labelMinutes.Name = "labelMinutes";
            this.labelMinutes.Size = new System.Drawing.Size(51, 38);
            this.labelMinutes.TabIndex = 5;
            this.labelMinutes.Text = "00";
            // 
            // buttonMinutePlus
            // 
            this.buttonMinutePlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.buttonMinutePlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMinutePlus.Location = new System.Drawing.Point(235, 88);
            this.buttonMinutePlus.Name = "buttonMinutePlus";
            this.buttonMinutePlus.Size = new System.Drawing.Size(43, 40);
            this.buttonMinutePlus.TabIndex = 4;
            this.buttonMinutePlus.Text = "+";
            this.buttonMinutePlus.UseVisualStyleBackColor = false;
            this.buttonMinutePlus.Click += new System.EventHandler(this.buttonMinutePlus_Click);
            // 
            // buttonMinuteMinus
            // 
            this.buttonMinuteMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonMinuteMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMinuteMinus.Location = new System.Drawing.Point(186, 88);
            this.buttonMinuteMinus.Name = "buttonMinuteMinus";
            this.buttonMinuteMinus.Size = new System.Drawing.Size(43, 40);
            this.buttonMinuteMinus.TabIndex = 3;
            this.buttonMinuteMinus.Text = "-";
            this.buttonMinuteMinus.UseVisualStyleBackColor = false;
            this.buttonMinuteMinus.Click += new System.EventHandler(this.buttonMinuteMinus_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(12, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 29);
            this.label3.TabIndex = 6;
            this.label3.Text = "Час";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(12, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 29);
            this.label4.TabIndex = 7;
            this.label4.Text = "Мин";
            // 
            // labelTimeTrigger
            // 
            this.labelTimeTrigger.AutoSize = true;
            this.labelTimeTrigger.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTimeTrigger.Location = new System.Drawing.Point(98, 326);
            this.labelTimeTrigger.Name = "labelTimeTrigger";
            this.labelTimeTrigger.Size = new System.Drawing.Size(92, 32);
            this.labelTimeTrigger.TabIndex = 8;
            this.labelTimeTrigger.Text = "label5";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(11, 297);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 29);
            this.label1.TabIndex = 9;
            this.label1.Text = "Будильник сработает:";
            // 
            // buttonOK
            // 
            this.buttonOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOK.Location = new System.Drawing.Point(17, 377);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(261, 48);
            this.buttonOK.TabIndex = 10;
            this.buttonOK.Text = "Установить";
            this.buttonOK.UseVisualStyleBackColor = false;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.Color.Silver;
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCancel.Location = new System.Drawing.Point(17, 448);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(261, 48);
            this.buttonCancel.TabIndex = 11;
            this.buttonCancel.Text = "Отменить";
            this.buttonCancel.UseVisualStyleBackColor = false;
            // 
            // checkBoxPm
            // 
            this.checkBoxPm.AutoSize = true;
            this.checkBoxPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBoxPm.Location = new System.Drawing.Point(17, 151);
            this.checkBoxPm.Name = "checkBoxPm";
            this.checkBoxPm.Size = new System.Drawing.Size(56, 24);
            this.checkBoxPm.TabIndex = 12;
            this.checkBoxPm.Text = "PM";
            this.checkBoxPm.UseVisualStyleBackColor = true;
            this.checkBoxPm.CheckedChanged += new System.EventHandler(this.checkBoxAm_CheckedChanged);
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(17, 212);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(261, 72);
            this.checkedListBox1.TabIndex = 14;
            // 
            // AlarmSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(293, 515);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.checkBoxPm);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelTimeTrigger);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelMinutes);
            this.Controls.Add(this.buttonMinutePlus);
            this.Controls.Add(this.buttonMinuteMinus);
            this.Controls.Add(this.labelHours);
            this.Controls.Add(this.buttonHourPlus);
            this.Controls.Add(this.buttonHourMinus);
            this.Name = "AlarmSettingsForm";
            this.Text = "AlarmSettingsForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonHourMinus;
        private System.Windows.Forms.Button buttonHourPlus;
        private System.Windows.Forms.Label labelHours;
        private System.Windows.Forms.Label labelMinutes;
        private System.Windows.Forms.Button buttonMinutePlus;
        private System.Windows.Forms.Button buttonMinuteMinus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label labelTimeTrigger;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.CheckBox checkBoxPm;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
    }
}
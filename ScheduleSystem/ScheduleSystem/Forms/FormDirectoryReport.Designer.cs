namespace ScheduleSystem.Forms
{
    partial class FormDirectoryReport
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
        private void InitializeComponent()
        {
            this.checkBoxAudiences = new System.Windows.Forms.CheckBox();
            this.checkBoxGroups = new System.Windows.Forms.CheckBox();
            this.checkBoxTeachers = new System.Windows.Forms.CheckBox();
            this.checkBoxDisciplines = new System.Windows.Forms.CheckBox();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkBoxAudiences
            // 
            this.checkBoxAudiences.AutoSize = true;
            this.checkBoxAudiences.Location = new System.Drawing.Point(12, 12);
            this.checkBoxAudiences.Name = "checkBoxAudiences";
            this.checkBoxAudiences.Size = new System.Drawing.Size(90, 19);
            this.checkBoxAudiences.TabIndex = 0;
            this.checkBoxAudiences.Text = "Аудитории";
            this.checkBoxAudiences.UseVisualStyleBackColor = true;
            // 
            // checkBoxGroups
            // 
            this.checkBoxGroups.AutoSize = true;
            this.checkBoxGroups.Location = new System.Drawing.Point(12, 37);
            this.checkBoxGroups.Name = "checkBoxGroups";
            this.checkBoxGroups.Size = new System.Drawing.Size(130, 19);
            this.checkBoxGroups.TabIndex = 1;
            this.checkBoxGroups.Text = "Группы студентов";
            this.checkBoxGroups.UseVisualStyleBackColor = true;
            // 
            // checkBoxTeachers
            // 
            this.checkBoxTeachers.AutoSize = true;
            this.checkBoxTeachers.Location = new System.Drawing.Point(12, 62);
            this.checkBoxTeachers.Name = "checkBoxTeachers";
            this.checkBoxTeachers.Size = new System.Drawing.Size(110, 19);
            this.checkBoxTeachers.TabIndex = 2;
            this.checkBoxTeachers.Text = "Преподаватели";
            this.checkBoxTeachers.UseVisualStyleBackColor = true;
            // 
            // checkBoxDisciplines
            // 
            this.checkBoxDisciplines.AutoSize = true;
            this.checkBoxDisciplines.Location = new System.Drawing.Point(12, 87);
            this.checkBoxDisciplines.Name = "checkBoxDisciplines";
            this.checkBoxDisciplines.Size = new System.Drawing.Size(100, 19);
            this.checkBoxDisciplines.TabIndex = 3;
            this.checkBoxDisciplines.Text = "Дисциплины";
            this.checkBoxDisciplines.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            this.buttonBuild.Location = new System.Drawing.Point(12, 120);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(200, 35);
            this.buttonBuild.TabIndex = 4;
            this.buttonBuild.Text = "Создать отчёт";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.ButtonBuild_Click);
            // 
            // FormDirectoryReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(224, 166);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.checkBoxDisciplines);
            this.Controls.Add(this.checkBoxTeachers);
            this.Controls.Add(this.checkBoxGroups);
            this.Controls.Add(this.checkBoxAudiences);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDirectoryReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчёт по справочникам";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.CheckBox checkBoxAudiences;
        private System.Windows.Forms.CheckBox checkBoxGroups;
        private System.Windows.Forms.CheckBox checkBoxTeachers;
        private System.Windows.Forms.CheckBox checkBoxDisciplines;
        private System.Windows.Forms.Button buttonBuild;
    }
}
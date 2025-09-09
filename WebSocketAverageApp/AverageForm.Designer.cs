namespace WebSocketTask
{
    partial class AverageForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.radioConection = new System.Windows.Forms.RadioButton();
            this.btnRecconect = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // radioConection
            // 
            this.radioConection.AutoSize = true;
            this.radioConection.BackColor = System.Drawing.SystemColors.Control;
            this.radioConection.Enabled = false;
            this.radioConection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioConection.Location = new System.Drawing.Point(77, 43);
            this.radioConection.Name = "radioConection";
            this.radioConection.Size = new System.Drawing.Size(13, 12);
            this.radioConection.TabIndex = 0;
            this.radioConection.UseVisualStyleBackColor = false;
            // 
            // btnRecconect
            // 
            this.btnRecconect.Location = new System.Drawing.Point(43, 61);
            this.btnRecconect.Name = "btnRecconect";
            this.btnRecconect.Size = new System.Drawing.Size(87, 42);
            this.btnRecconect.TabIndex = 2;
            this.btnRecconect.Text = "Повторить подключение";
            this.btnRecconect.UseVisualStyleBackColor = true;
            this.btnRecconect.Click += new System.EventHandler(this.btnRecconect_Click);
            // 
            // AverageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(164, 142);
            this.Controls.Add(this.btnRecconect);
            this.Controls.Add(this.radioConection);
            this.Name = "AverageForm";
            this.Text = "Форма подсчета среднего значения";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioConection;
        private System.Windows.Forms.Button btnRecconect;
    }
}


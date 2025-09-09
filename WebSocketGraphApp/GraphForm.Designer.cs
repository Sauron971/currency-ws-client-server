namespace WebSocketAverageApp
{
    partial class GraphForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.radioConnection = new System.Windows.Forms.RadioButton();
            this.btnRecconect = new System.Windows.Forms.Button();
            this.chartCurrency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartCurrency)).BeginInit();
            this.SuspendLayout();
            // 
            // radioConnection
            // 
            this.radioConnection.AutoSize = true;
            this.radioConnection.Enabled = false;
            this.radioConnection.Location = new System.Drawing.Point(49, 377);
            this.radioConnection.Name = "radioConnection";
            this.radioConnection.Size = new System.Drawing.Size(14, 13);
            this.radioConnection.TabIndex = 0;
            this.radioConnection.TabStop = true;
            this.radioConnection.UseVisualStyleBackColor = true;
            // 
            // btnRecconect
            // 
            this.btnRecconect.Location = new System.Drawing.Point(12, 396);
            this.btnRecconect.Name = "btnRecconect";
            this.btnRecconect.Size = new System.Drawing.Size(87, 42);
            this.btnRecconect.TabIndex = 1;
            this.btnRecconect.Text = "Повторить подключение";
            this.btnRecconect.UseVisualStyleBackColor = true;
            this.btnRecconect.Click += new System.EventHandler(this.btnRecconect_Click);
            // 
            // chartCurrency
            // 
            chartArea2.Name = "ChartArea1";
            this.chartCurrency.ChartAreas.Add(chartArea2);
            this.chartCurrency.Location = new System.Drawing.Point(189, 12);
            this.chartCurrency.Name = "chartCurrency";
            this.chartCurrency.Size = new System.Drawing.Size(599, 426);
            this.chartCurrency.TabIndex = 2;
            this.chartCurrency.Text = "chart1";
            // 
            // GraphForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chartCurrency);
            this.Controls.Add(this.btnRecconect);
            this.Controls.Add(this.radioConnection);
            this.Name = "GraphForm";
            this.Text = "Форма графика";
            ((System.ComponentModel.ISupportInitialize)(this.chartCurrency)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioConnection;
        private System.Windows.Forms.Button btnRecconect;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCurrency;
    }
}


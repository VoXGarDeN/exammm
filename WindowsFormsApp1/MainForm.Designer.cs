namespace LibraryApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnAcquisition = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnBooks
            // 
            this.btnBooks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBooks.Location = new System.Drawing.Point(70, 50);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Size = new System.Drawing.Size(200, 40);
            this.btnBooks.TabIndex = 0;
            this.btnBooks.Text = "Каталог книг";
            this.btnBooks.UseVisualStyleBackColor = true;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // btnAcquisition
            // 
            this.btnAcquisition.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAcquisition.Location = new System.Drawing.Point(70, 110);
            this.btnAcquisition.Name = "btnAcquisition";
            this.btnAcquisition.Size = new System.Drawing.Size(200, 40);
            this.btnAcquisition.TabIndex = 1;
            this.btnAcquisition.Text = "Поступление книг";
            this.btnAcquisition.UseVisualStyleBackColor = true;
            this.btnAcquisition.Click += new System.EventHandler(this.btnAcquisition_Click);
            // 
            // btnReport
            // 
            this.btnReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnReport.Location = new System.Drawing.Point(70, 170);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(200, 40);
            this.btnReport.TabIndex = 2;
            this.btnReport.Text = "Отчёт по поступлениям";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 261);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnAcquisition);
            this.Controls.Add(this.btnBooks);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Библиотека – Главное меню";
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Button btnAcquisition;
        private System.Windows.Forms.Button btnReport;
    }
}
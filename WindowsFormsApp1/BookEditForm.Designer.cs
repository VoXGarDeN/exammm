namespace LibraryApp
{
    partial class BookEditForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLibraryCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPublicationYear = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPublisher = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.clbAuthors = new System.Windows.Forms.CheckedListBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpAcquisitionDate = new System.Windows.Forms.DateTimePicker();
            this.panelInitialCopies = new System.Windows.Forms.Panel();
            this.nudInitialCopies = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.panelInitialCopies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialCopies)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(140, 17);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(300, 20);
            this.txtTitle.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Библиотечный шифр:";
            // 
            // txtLibraryCode
            // 
            this.txtLibraryCode.Location = new System.Drawing.Point(140, 47);
            this.txtLibraryCode.Name = "txtLibraryCode";
            this.txtLibraryCode.Size = new System.Drawing.Size(150, 20);
            this.txtLibraryCode.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Год издания:";
            // 
            // txtPublicationYear
            // 
            this.txtPublicationYear.Location = new System.Drawing.Point(140, 77);
            this.txtPublicationYear.Name = "txtPublicationYear";
            this.txtPublicationYear.Size = new System.Drawing.Size(100, 20);
            this.txtPublicationYear.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Место издания:";
            // 
            // txtPlace
            // 
            this.txtPlace.Location = new System.Drawing.Point(140, 107);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.Size = new System.Drawing.Size(200, 20);
            this.txtPlace.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Издательство:";
            // 
            // txtPublisher
            // 
            this.txtPublisher.Location = new System.Drawing.Point(140, 137);
            this.txtPublisher.Name = "txtPublisher";
            this.txtPublisher.Size = new System.Drawing.Size(200, 20);
            this.txtPublisher.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Авторы:";
            // 
            // clbAuthors
            // 
            this.clbAuthors.CheckOnClick = true;
            this.clbAuthors.FormattingEnabled = true;
            this.clbAuthors.Location = new System.Drawing.Point(140, 205);
            this.clbAuthors.Name = "clbAuthors";
            this.clbAuthors.Size = new System.Drawing.Size(300, 154);
            this.clbAuthors.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(260, 440);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 30);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(355, 440);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 30);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Дата поступления:";
            // 
            // dtpAcquisitionDate
            // 
            this.dtpAcquisitionDate.Location = new System.Drawing.Point(140, 172);
            this.dtpAcquisitionDate.Name = "dtpAcquisitionDate";
            this.dtpAcquisitionDate.Size = new System.Drawing.Size(150, 20);
            this.dtpAcquisitionDate.TabIndex = 15;
            // 
            // panelInitialCopies
            // 
            this.panelInitialCopies.Controls.Add(this.nudInitialCopies);
            this.panelInitialCopies.Controls.Add(this.label8);
            this.panelInitialCopies.Location = new System.Drawing.Point(23, 370);
            this.panelInitialCopies.Name = "panelInitialCopies";
            this.panelInitialCopies.Size = new System.Drawing.Size(417, 55);
            this.panelInitialCopies.TabIndex = 16;
            // 
            // nudInitialCopies
            // 
            this.nudInitialCopies.Location = new System.Drawing.Point(180, 8);
            this.nudInitialCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudInitialCopies.Name = "nudInitialCopies";
            this.nudInitialCopies.Size = new System.Drawing.Size(70, 20);
            this.nudInitialCopies.TabIndex = 1;
            this.nudInitialCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(3, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(172, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Количество экземпляров сразу:";
            // 
            // BookEditForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(464, 491);
            this.Controls.Add(this.panelInitialCopies);
            this.Controls.Add(this.dtpAcquisitionDate);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.clbAuthors);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtPublisher);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtPlace);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPublicationYear);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtLibraryCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BookEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Книга";
            this.Load += new System.EventHandler(this.BookEditForm_Load);
            this.panelInitialCopies.ResumeLayout(false);
            this.panelInitialCopies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInitialCopies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLibraryCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPublicationYear;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPublisher;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckedListBox clbAuthors;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpAcquisitionDate;
        private System.Windows.Forms.Panel panelInitialCopies;
        private System.Windows.Forms.NumericUpDown nudInitialCopies;
        private System.Windows.Forms.Label label8;
    }
}
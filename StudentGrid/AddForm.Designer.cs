namespace StudentGrid
{
    partial class AddForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pFooter = new System.Windows.Forms.Panel();
            this.bSave = new System.Windows.Forms.Button();
            this.bClose = new System.Windows.Forms.Button();
            this.pContent = new System.Windows.Forms.Panel();
            this.cbSpeciality = new System.Windows.Forms.ComboBox();
            this.nSemester = new System.Windows.Forms.NumericUpDown();
            this.tSurname = new System.Windows.Forms.TextBox();
            this.tSecondName = new System.Windows.Forms.TextBox();
            this.tName = new System.Windows.Forms.TextBox();
            this.tFaculty = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cUni = new System.Windows.Forms.ComboBox();
            this.cDegree = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.pFooter.SuspendLayout();
            this.pContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nSemester)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.pFooter, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.pContent, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(278, 377);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // pFooter
            // 
            this.pFooter.Controls.Add(this.bSave);
            this.pFooter.Controls.Add(this.bClose);
            this.pFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pFooter.Location = new System.Drawing.Point(3, 350);
            this.pFooter.Name = "pFooter";
            this.pFooter.Size = new System.Drawing.Size(272, 24);
            this.pFooter.TabIndex = 0;
            // 
            // bSave
            // 
            this.bSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bSave.Location = new System.Drawing.Point(107, 1);
            this.bSave.Name = "bSave";
            this.bSave.Size = new System.Drawing.Size(75, 23);
            this.bSave.TabIndex = 1;
            this.bSave.Text = "Save";
            this.bSave.UseVisualStyleBackColor = true;
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.Location = new System.Drawing.Point(188, 0);
            this.bClose.Name = "bClose";
            this.bClose.Size = new System.Drawing.Size(75, 23);
            this.bClose.TabIndex = 0;
            this.bClose.Text = "Close";
            this.bClose.UseVisualStyleBackColor = true;
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // pContent
            // 
            this.pContent.Controls.Add(this.cDegree);
            this.pContent.Controls.Add(this.cUni);
            this.pContent.Controls.Add(this.label8);
            this.pContent.Controls.Add(this.label7);
            this.pContent.Controls.Add(this.cbSpeciality);
            this.pContent.Controls.Add(this.nSemester);
            this.pContent.Controls.Add(this.tSurname);
            this.pContent.Controls.Add(this.tSecondName);
            this.pContent.Controls.Add(this.tName);
            this.pContent.Controls.Add(this.tFaculty);
            this.pContent.Controls.Add(this.label6);
            this.pContent.Controls.Add(this.label5);
            this.pContent.Controls.Add(this.label4);
            this.pContent.Controls.Add(this.label3);
            this.pContent.Controls.Add(this.label2);
            this.pContent.Controls.Add(this.label1);
            this.pContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pContent.Location = new System.Drawing.Point(3, 3);
            this.pContent.Name = "pContent";
            this.pContent.Size = new System.Drawing.Size(272, 341);
            this.pContent.TabIndex = 1;
            // 
            // cbSpeciality
            // 
            this.cbSpeciality.FormattingEnabled = true;
            this.cbSpeciality.Location = new System.Drawing.Point(107, 216);
            this.cbSpeciality.Name = "cbSpeciality";
            this.cbSpeciality.Size = new System.Drawing.Size(156, 24);
            this.cbSpeciality.TabIndex = 11;
            // 
            // nSemester
            // 
            this.nSemester.Location = new System.Drawing.Point(107, 175);
            this.nSemester.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.nSemester.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nSemester.Name = "nSemester";
            this.nSemester.Size = new System.Drawing.Size(156, 22);
            this.nSemester.TabIndex = 10;
            this.nSemester.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tSurname
            // 
            this.tSurname.Location = new System.Drawing.Point(107, 139);
            this.tSurname.Name = "tSurname";
            this.tSurname.Size = new System.Drawing.Size(156, 22);
            this.tSurname.TabIndex = 9;
            // 
            // tSecondName
            // 
            this.tSecondName.Location = new System.Drawing.Point(107, 98);
            this.tSecondName.Name = "tSecondName";
            this.tSecondName.Size = new System.Drawing.Size(156, 22);
            this.tSecondName.TabIndex = 8;
            // 
            // tName
            // 
            this.tName.Location = new System.Drawing.Point(107, 60);
            this.tName.Name = "tName";
            this.tName.Size = new System.Drawing.Size(156, 22);
            this.tName.TabIndex = 7;
            // 
            // tFaculty
            // 
            this.tFaculty.Location = new System.Drawing.Point(107, 22);
            this.tFaculty.Name = "tFaculty";
            this.tFaculty.Size = new System.Drawing.Size(156, 22);
            this.tFaculty.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 216);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Speciality: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Semester: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Surname:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Second Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Faculty NO: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(72, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "University: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 296);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 16);
            this.label8.TabIndex = 13;
            this.label8.Text = "Degree:";
            // 
            // cUni
            // 
            this.cUni.FormattingEnabled = true;
            this.cUni.Location = new System.Drawing.Point(107, 259);
            this.cUni.Name = "cUni";
            this.cUni.Size = new System.Drawing.Size(156, 24);
            this.cUni.TabIndex = 14;
            // 
            // cDegree
            // 
            this.cDegree.FormattingEnabled = true;
            this.cDegree.Location = new System.Drawing.Point(107, 296);
            this.cDegree.Name = "cDegree";
            this.cDegree.Size = new System.Drawing.Size(156, 24);
            this.cDegree.TabIndex = 15;
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(278, 377);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "AddForm";
            this.Text = "AddForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pFooter.ResumeLayout(false);
            this.pContent.ResumeLayout(false);
            this.pContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nSemester)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pFooter;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.Button bClose;
        private System.Windows.Forms.Panel pContent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tFaculty;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tName;
        private System.Windows.Forms.TextBox tSecondName;
        private System.Windows.Forms.TextBox tSurname;
        private System.Windows.Forms.NumericUpDown nSemester;
        private System.Windows.Forms.ComboBox cbSpeciality;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cDegree;
        private System.Windows.Forms.ComboBox cUni;
    }
}
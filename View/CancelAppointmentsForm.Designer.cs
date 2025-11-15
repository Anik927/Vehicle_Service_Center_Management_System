namespace Final_Project.View
{
    partial class CancelAppointmentsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.AppointmenttextBox = new System.Windows.Forms.TextBox();
            this.tokenNumberTextBox = new System.Windows.Forms.TextBox();
            this.createdByTextBox = new System.Windows.Forms.TextBox();
            this.statusTextBox = new System.Windows.Forms.TextBox();
            this.CusIDTextBox = new System.Windows.Forms.TextBox();
            this.MecIDTextBox = new System.Windows.Forms.TextBox();
            this.dateTextBox7 = new System.Windows.Forms.TextBox();
            this.removeButton = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.yearDropDownBox = new System.Windows.Forms.ComboBox();
            this.monthDropDownBox = new System.Windows.Forms.ComboBox();
            this.daysDropDownBox = new System.Windows.Forms.ComboBox();
            this.rescheduleButton = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.button12 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Copperplate Gothic Light", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridView1.Location = new System.Drawing.Point(20, 213);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(759, 225);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(116, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "Appointment ID: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(116, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 12);
            this.label2.TabIndex = 7;
            this.label2.Text = "Customer ID: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(116, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 12);
            this.label3.TabIndex = 8;
            this.label3.Text = "Mechanic ID: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(116, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 12);
            this.label4.TabIndex = 9;
            this.label4.Text = "Scheduled Date: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(116, 181);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 12);
            this.label5.TabIndex = 10;
            this.label5.Text = "Status: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(445, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 12);
            this.label6.TabIndex = 11;
            this.label6.Text = "Created By: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(445, 88);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 12);
            this.label7.TabIndex = 12;
            this.label7.Text = "Token Number:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Copperplate Gothic Light", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(159, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(497, 21);
            this.label8.TabIndex = 13;
            this.label8.Text = "Choose Appointment To Cancel/Reschedule";
            // 
            // AppointmenttextBox
            // 
            this.AppointmenttextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.AppointmenttextBox.Location = new System.Drawing.Point(267, 53);
            this.AppointmenttextBox.Name = "AppointmenttextBox";
            this.AppointmenttextBox.ReadOnly = true;
            this.AppointmenttextBox.Size = new System.Drawing.Size(155, 19);
            this.AppointmenttextBox.TabIndex = 14;
            // 
            // tokenNumberTextBox
            // 
            this.tokenNumberTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.tokenNumberTextBox.Location = new System.Drawing.Point(580, 85);
            this.tokenNumberTextBox.Name = "tokenNumberTextBox";
            this.tokenNumberTextBox.ReadOnly = true;
            this.tokenNumberTextBox.Size = new System.Drawing.Size(122, 19);
            this.tokenNumberTextBox.TabIndex = 15;
            // 
            // createdByTextBox
            // 
            this.createdByTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.createdByTextBox.Location = new System.Drawing.Point(580, 49);
            this.createdByTextBox.Name = "createdByTextBox";
            this.createdByTextBox.ReadOnly = true;
            this.createdByTextBox.Size = new System.Drawing.Size(122, 19);
            this.createdByTextBox.TabIndex = 16;
            // 
            // statusTextBox
            // 
            this.statusTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.statusTextBox.Location = new System.Drawing.Point(267, 178);
            this.statusTextBox.Name = "statusTextBox";
            this.statusTextBox.ReadOnly = true;
            this.statusTextBox.Size = new System.Drawing.Size(155, 19);
            this.statusTextBox.TabIndex = 17;
            // 
            // CusIDTextBox
            // 
            this.CusIDTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.CusIDTextBox.Location = new System.Drawing.Point(267, 87);
            this.CusIDTextBox.Name = "CusIDTextBox";
            this.CusIDTextBox.ReadOnly = true;
            this.CusIDTextBox.Size = new System.Drawing.Size(155, 19);
            this.CusIDTextBox.TabIndex = 18;
            // 
            // MecIDTextBox
            // 
            this.MecIDTextBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.MecIDTextBox.Location = new System.Drawing.Point(267, 118);
            this.MecIDTextBox.Name = "MecIDTextBox";
            this.MecIDTextBox.ReadOnly = true;
            this.MecIDTextBox.Size = new System.Drawing.Size(155, 19);
            this.MecIDTextBox.TabIndex = 19;
            // 
            // dateTextBox7
            // 
            this.dateTextBox7.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.dateTextBox7.Location = new System.Drawing.Point(267, 149);
            this.dateTextBox7.Name = "dateTextBox7";
            this.dateTextBox7.ReadOnly = true;
            this.dateTextBox7.Size = new System.Drawing.Size(155, 19);
            this.dateTextBox7.TabIndex = 20;
            // 
            // removeButton
            // 
            this.removeButton.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.removeButton.Location = new System.Drawing.Point(704, 184);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(75, 23);
            this.removeButton.TabIndex = 21;
            this.removeButton.Text = "Remove";
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Click += new System.EventHandler(this.button1_Click);
            this.removeButton.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.removeButton.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Final_Project.Properties.Resources.back;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 27);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(445, 124);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 12);
            this.label9.TabIndex = 22;
            this.label9.Text = "Reschedule Date:";
            // 
            // yearDropDownBox
            // 
            this.yearDropDownBox.DropDownHeight = 139;
            this.yearDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.yearDropDownBox.FormattingEnabled = true;
            this.yearDropDownBox.IntegralHeight = false;
            this.yearDropDownBox.Items.AddRange(new object[] {
            "2025",
            "2026",
            "2027",
            "2028",
            "2029"});
            this.yearDropDownBox.Location = new System.Drawing.Point(731, 121);
            this.yearDropDownBox.MaxDropDownItems = 10;
            this.yearDropDownBox.Name = "yearDropDownBox";
            this.yearDropDownBox.Size = new System.Drawing.Size(57, 20);
            this.yearDropDownBox.TabIndex = 108;
            this.yearDropDownBox.Text = "Year";
            // 
            // monthDropDownBox
            // 
            this.monthDropDownBox.DropDownHeight = 139;
            this.monthDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.monthDropDownBox.FormattingEnabled = true;
            this.monthDropDownBox.IntegralHeight = false;
            this.monthDropDownBox.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.monthDropDownBox.Location = new System.Drawing.Point(636, 121);
            this.monthDropDownBox.MaxDropDownItems = 10;
            this.monthDropDownBox.Name = "monthDropDownBox";
            this.monthDropDownBox.Size = new System.Drawing.Size(90, 20);
            this.monthDropDownBox.TabIndex = 107;
            this.monthDropDownBox.Text = "Month";
            // 
            // daysDropDownBox
            // 
            this.daysDropDownBox.DropDownHeight = 139;
            this.daysDropDownBox.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.daysDropDownBox.FormattingEnabled = true;
            this.daysDropDownBox.IntegralHeight = false;
            this.daysDropDownBox.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31"});
            this.daysDropDownBox.Location = new System.Drawing.Point(580, 121);
            this.daysDropDownBox.MaxDropDownItems = 10;
            this.daysDropDownBox.Name = "daysDropDownBox";
            this.daysDropDownBox.Size = new System.Drawing.Size(50, 20);
            this.daysDropDownBox.TabIndex = 106;
            this.daysDropDownBox.Text = "Day";
            // 
            // rescheduleButton
            // 
            this.rescheduleButton.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.rescheduleButton.Location = new System.Drawing.Point(589, 184);
            this.rescheduleButton.Name = "rescheduleButton";
            this.rescheduleButton.Size = new System.Drawing.Size(92, 23);
            this.rescheduleButton.TabIndex = 109;
            this.rescheduleButton.Text = "Reschedule";
            this.rescheduleButton.UseVisualStyleBackColor = true;
            this.rescheduleButton.Click += new System.EventHandler(this.rescheduleButton_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Working",
            "Done",
            "Pending",
            "Canceled"});
            this.comboBox1.Location = new System.Drawing.Point(580, 152);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 20);
            this.comboBox1.TabIndex = 111;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.label10.Location = new System.Drawing.Point(445, 156);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(125, 12);
            this.label10.TabIndex = 110;
            this.label10.Text = "Change Job Status :";
            // 
            // button12
            // 
            this.button12.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.button12.Location = new System.Drawing.Point(495, 184);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(75, 23);
            this.button12.TabIndex = 112;
            this.button12.Text = "Update";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // CancelAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.rescheduleButton);
            this.Controls.Add(this.yearDropDownBox);
            this.Controls.Add(this.monthDropDownBox);
            this.Controls.Add(this.daysDropDownBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.dateTextBox7);
            this.Controls.Add(this.MecIDTextBox);
            this.Controls.Add(this.CusIDTextBox);
            this.Controls.Add(this.statusTextBox);
            this.Controls.Add(this.createdByTextBox);
            this.Controls.Add(this.tokenNumberTextBox);
            this.Controls.Add(this.AppointmenttextBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "CancelAppointmentsForm";
            this.Text = "CancelAppointmentsForm";
            this.Load += new System.EventHandler(this.CancelAppointmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox AppointmenttextBox;
        private System.Windows.Forms.TextBox tokenNumberTextBox;
        private System.Windows.Forms.TextBox createdByTextBox;
        private System.Windows.Forms.TextBox statusTextBox;
        private System.Windows.Forms.TextBox CusIDTextBox;
        private System.Windows.Forms.TextBox MecIDTextBox;
        private System.Windows.Forms.TextBox dateTextBox7;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox yearDropDownBox;
        private System.Windows.Forms.ComboBox monthDropDownBox;
        private System.Windows.Forms.ComboBox daysDropDownBox;
        private System.Windows.Forms.Button rescheduleButton;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button12;
    }
}
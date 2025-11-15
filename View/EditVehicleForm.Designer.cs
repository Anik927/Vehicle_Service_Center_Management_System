namespace Final_Project.View
{
    partial class EditVehicleForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.customerIDLabel = new System.Windows.Forms.Label();
            this.rescheduleButton = new System.Windows.Forms.Button();
            this.removeButton = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.vehicleIDLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.modelLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.textBox2.Location = new System.Drawing.Point(310, 107);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(170, 19);
            this.textBox2.TabIndex = 125;
            // 
            // customerIDLabel
            // 
            this.customerIDLabel.AutoSize = true;
            this.customerIDLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.customerIDLabel.Location = new System.Drawing.Point(150, 110);
            this.customerIDLabel.Name = "customerIDLabel";
            this.customerIDLabel.Size = new System.Drawing.Size(86, 12);
            this.customerIDLabel.TabIndex = 124;
            this.customerIDLabel.Text = "Customer ID :";
            // 
            // rescheduleButton
            // 
            this.rescheduleButton.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.rescheduleButton.Location = new System.Drawing.Point(388, 196);
            this.rescheduleButton.Name = "rescheduleButton";
            this.rescheduleButton.Size = new System.Drawing.Size(72, 23);
            this.rescheduleButton.TabIndex = 123;
            this.rescheduleButton.Text = "Update";
            this.rescheduleButton.UseVisualStyleBackColor = true;
            this.rescheduleButton.Click += new System.EventHandler(this.rescheduleButton_Click);
            // 
            // removeButton
            // 
            this.removeButton.Font = new System.Drawing.Font("Copperplate Gothic Light", 9F);
            this.removeButton.Location = new System.Drawing.Point(483, 196);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(75, 23);
            this.removeButton.TabIndex = 122;
            this.removeButton.Text = "Remove";
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Click += new System.EventHandler(this.removeButton_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.textBox1.Location = new System.Drawing.Point(310, 78);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(170, 19);
            this.textBox1.TabIndex = 121;
            // 
            // textBox4
            // 
            this.textBox4.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.textBox4.Location = new System.Drawing.Point(310, 167);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(170, 19);
            this.textBox4.TabIndex = 120;
            // 
            // vehicleIDLabel
            // 
            this.vehicleIDLabel.AutoSize = true;
            this.vehicleIDLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.vehicleIDLabel.Location = new System.Drawing.Point(150, 81);
            this.vehicleIDLabel.Name = "vehicleIDLabel";
            this.vehicleIDLabel.Size = new System.Drawing.Size(75, 12);
            this.vehicleIDLabel.TabIndex = 119;
            this.vehicleIDLabel.Text = "Vehicle ID : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.label1.Location = new System.Drawing.Point(150, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 12);
            this.label1.TabIndex = 118;
            this.label1.Text = "License Plate : ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Copperplate Gothic Light", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(184, 14);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(262, 21);
            this.label8.TabIndex = 117;
            this.label8.Text = "Choose Vehicle to Edit";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Copperplate Gothic Light", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridView1.Location = new System.Drawing.Point(100, 225);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(458, 225);
            this.dataGridView1.TabIndex = 115;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Final_Project.Properties.Resources.back;
            this.pictureBox1.Location = new System.Drawing.Point(12, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 27);
            this.pictureBox1.TabIndex = 116;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.textBox3.Location = new System.Drawing.Point(310, 138);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(170, 19);
            this.textBox3.TabIndex = 128;
            // 
            // modelLabel
            // 
            this.modelLabel.AutoSize = true;
            this.modelLabel.Font = new System.Drawing.Font("Copperplate Gothic Light", 8F);
            this.modelLabel.Location = new System.Drawing.Point(150, 141);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(53, 12);
            this.modelLabel.TabIndex = 127;
            this.modelLabel.Text = "Model : ";
            // 
            // EditVehicleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 462);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.modelLabel);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.customerIDLabel);
            this.Controls.Add(this.rescheduleButton);
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.vehicleIDLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "EditVehicleForm";
            this.Text = "EditVehicleForm";
            this.Load += new System.EventHandler(this.EditVehicleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label customerIDLabel;
        private System.Windows.Forms.Button rescheduleButton;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label vehicleIDLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label modelLabel;
    }
}
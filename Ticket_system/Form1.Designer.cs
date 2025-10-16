namespace Ticket_system
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            button1 = new Button();
            textBox1 = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label8 = new Label();
            maskedTextBox2 = new MaskedTextBox();
            label9 = new Label();
            label7 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            comboBox2 = new ComboBox();
            label3 = new Label();
            label6 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            button2 = new Button();
            textBox4 = new TextBox();
            label17 = new Label();
            label15 = new Label();
            textBox3 = new TextBox();
            maskedTextBox3 = new MaskedTextBox();
            label16 = new Label();
            label14 = new Label();
            textBox2 = new TextBox();
            label12 = new Label();
            label5 = new Label();
            label13 = new Label();
            label4 = new Label();
            listBox1 = new ListBox();
            button3 = new Button();
            button4 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DeepSkyBlue;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(584, 116);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOrange;
            label1.Location = new Point(272, 28);
            label1.Name = "label1";
            label1.Size = new Size(259, 54);
            label1.TabIndex = 2;
            label1.Text = "Travel Ticket";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.travel_transmit_route_tourism_flight_icon_133654;
            pictureBox1.Location = new Point(33, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(176, 85);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(maskedTextBox2);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.ForeColor = SystemColors.ButtonHighlight;
            groupBox1.Location = new Point(12, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(260, 218);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Marşrut";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkMagenta;
            button1.Font = new Font("Segoe UI", 10F);
            button1.Location = new Point(223, 33);
            button1.Name = "button1";
            button1.Size = new Size(31, 52);
            button1.TabIndex = 1;
            button1.Text = "<>";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(113, 156);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 11;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F);
            label10.Location = new Point(22, 159);
            label10.Name = "label10";
            label10.Size = new Size(32, 20);
            label10.TabIndex = 10;
            label10.Text = "Yer:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(21, 164);
            label11.Name = "label11";
            label11.Size = new Size(0, 15);
            label11.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(22, 126);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 8;
            label8.Text = "Saat:";
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new Point(113, 124);
            maskedTextBox2.Mask = "00:00";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(121, 23);
            maskedTextBox2.TabIndex = 7;
            maskedTextBox2.ValidatingType = typeof(DateTime);
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(21, 131);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(21, 95);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 5;
            label7.Text = "Tarix:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(113, 92);
            maskedTextBox1.Mask = "00/00/0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(121, 23);
            maskedTextBox1.TabIndex = 4;
            maskedTextBox1.ValidatingType = typeof(DateTime);
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Bakı", "İstanbul", "Berlin", "Astana", "Vyana", "Seul", "Tehran" });
            comboBox2.Location = new Point(113, 62);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(106, 23);
            comboBox2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 99);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(21, 65);
            label6.Name = "label6";
            label6.Size = new Size(59, 20);
            label6.TabIndex = 2;
            label6.Text = "Haraya:";
            label6.Click += label6_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Bakı", "İstanbul", "Berlin", "Astana", "Vyana", "Seul", "Tehran", "" });
            comboBox1.Location = new Point(113, 33);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(106, 23);
            comboBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(21, 36);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 0;
            label2.Text = "Haradan:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(maskedTextBox3);
            groupBox2.Controls.Add(label16);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label4);
            groupBox2.ForeColor = SystemColors.ButtonHighlight;
            groupBox2.Location = new Point(311, 122);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(260, 218);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sərnişin məlumatları";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkOrange;
            button2.ForeColor = Color.FloralWhite;
            button2.Location = new Point(67, 164);
            button2.Name = "button2";
            button2.Size = new Size(120, 32);
            button2.TabIndex = 2;
            button2.Text = "Bilet Al ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(117, 131);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(121, 23);
            textBox4.TabIndex = 18;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 11F);
            label17.Location = new Point(25, 131);
            label17.Name = "label17";
            label17.Size = new Size(49, 20);
            label17.TabIndex = 17;
            label17.Text = "Email:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 11F);
            label15.Location = new Point(25, 99);
            label15.Name = "label15";
            label15.Size = new Size(61, 20);
            label15.TabIndex = 14;
            label15.Text = "Telefon:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(117, 65);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(121, 23);
            textBox3.TabIndex = 16;
            // 
            // maskedTextBox3
            // 
            maskedTextBox3.Location = new Point(117, 96);
            maskedTextBox3.Mask = "(994) 000-0000";
            maskedTextBox3.Name = "maskedTextBox3";
            maskedTextBox3.Size = new Size(121, 23);
            maskedTextBox3.TabIndex = 13;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(25, 103);
            label16.Name = "label16";
            label16.Size = new Size(0, 15);
            label16.TabIndex = 12;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 11F);
            label14.Location = new Point(25, 65);
            label14.Name = "label14";
            label14.Size = new Size(31, 20);
            label14.TabIndex = 15;
            label14.Text = "Fin:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(117, 33);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(121, 23);
            textBox2.TabIndex = 14;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(25, 88);
            label12.Name = "label12";
            label12.Size = new Size(0, 20);
            label12.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(94, 108);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 3;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(25, 37);
            label13.Name = "label13";
            label13.Size = new Size(88, 19);
            label13.TabIndex = 12;
            label13.Text = "Ad və Soyad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 124);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 2;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(12, 346);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(560, 64);
            listBox1.TabIndex = 1;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkOrange;
            button3.ForeColor = Color.FloralWhite;
            button3.Location = new Point(12, 417);
            button3.Name = "button3";
            button3.Size = new Size(144, 32);
            button3.TabIndex = 19;
            button3.Text = "Siyahıdan Sil";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkOrange;
            button4.ForeColor = Color.FloralWhite;
            button4.Location = new Point(428, 417);
            button4.Name = "button4";
            button4.Size = new Size(144, 32);
            button4.TabIndex = 20;
            button4.Text = "Proqramdan Çıxış";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(584, 461);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBox1);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label5;
        private Label label4;
        private Label label3;
        private MaskedTextBox maskedTextBox1;
        private ComboBox comboBox2;
        private Label label6;
        private ComboBox comboBox1;
        private Label label10;
        private Label label11;
        private Label label8;
        private MaskedTextBox maskedTextBox2;
        private Label label9;
        private Label label7;
        private TextBox textBox1;
        private TextBox textBox4;
        private Label label17;
        private Label label15;
        private TextBox textBox3;
        private MaskedTextBox maskedTextBox3;
        private Label label16;
        private Label label14;
        private TextBox textBox2;
        private Label label12;
        private Label label13;
        private Button button1;
        private Button button2;
        private ListBox listBox1;
        private Button button3;
        private Button button4;
    }
}

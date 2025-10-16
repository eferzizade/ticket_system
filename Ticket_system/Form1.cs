namespace Ticket_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String capital = comboBox1.Text;
            comboBox1.Text = comboBox2.Text;
            comboBox2.Text = capital;
        }
        int c = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || comboBox2.Text == "" || textBox1.Text == "" || textBox2.Text == ""
    || textBox3.Text == "" || textBox4.Text == "" || maskedTextBox1.Text == "" ||
    maskedTextBox2.Text == "" || maskedTextBox3.Text == "")
            {
                MessageBox.Show("Xanalar tam doldurulmalıdır!", "Melumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (comboBox1.Text == comboBox2.Text)
                {
                    MessageBox.Show("Şəhər adları fərqli seçilməlidir!", "Xeta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    c++;
                    listBox1.Items.Add(c + ") " + "Haradan: " + comboBox1.Text + " " + " Haraya: " + comboBox2.Text + " " + " Tarix: " + maskedTextBox1.Text + " " + " Saat: " + maskedTextBox2.Text + " " + " Yer:" + textBox1.Text);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult n = MessageBox.Show("Bileti silmək istəyirsiniz?", "Melumat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (n == DialogResult.Yes)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult s = MessageBox.Show("Çıxmaq istəyirsiniz?", "Melumat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (s == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

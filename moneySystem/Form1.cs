namespace moneySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Zəhmət olmasa məbləği daxil edin!");
                return;
            }
            int amount = int.Parse(textBox1.Text);
            if (amount < 1)
            {
                MessageBox.Show("Məbləğ 1 və ya ondan böyük olmalıdır!");
                return;
            }
            int n500 = 0, n200 = 0, n100 = 0, n50 = 0, n20 = 0, n10 = 0, n5 = 0, n1 = 0;
            if (amount >= 500)
            {
                n500 = amount / 500;
                amount = amount % 500;
            }
            if (amount >= 200)
            {
                n200 = amount / 200;
                amount = amount % 200;
            }
            if (amount >= 100)
            {
                n100 = amount / 100;
                amount = amount % 100;
            }
            if (amount >= 50)
            {
                n50 = amount / 50;
                amount = amount % 50;
            }
            if (amount >= 20)
            {
                n20 = amount / 20;
                amount = amount % 20;
            }
            if (amount >= 10)
            {
                n10 = amount / 10;
                amount = amount % 10;
            }
            if (amount >= 5)
            {
                n5 = amount / 5;
                amount = amount % 5;
            }
            if (amount >= 1)
            {
                n1 = amount / 1;
                amount = amount % 1;
            }
            label2.Text = n500 + " ədəd";
            label3.Text = n200 + " ədəd";
            label4.Text = n100 + " ədəd";
            label5.Text = n50 + " ədəd";
            label6.Text = n20 + " ədəd";
            label7.Text = n10 + " ədəd";
            label8.Text = n5 + " ədəd";
            label9.Text = n1 + " ədəd";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label2.Text = "500 manat";
            label3.Text = "200 manat";
            label4.Text = "100 manat";
            label5.Text = "50 manat";
            label6.Text = "20 manat";
            label7.Text = "10 manat";
            label8.Text = "5 manat";
            label9.Text = "1 manat";
        }



       
        }
    }


namespace MyForm
{
    public partial class Form1 : Form
    {
        private decimal _memoryNum;
        private string _operation;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _memoryNum = decimal.Parse(textBox1.Text);
            _operation = "+";
            textBox1.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var tempNum = decimal.Parse(textBox1.Text);
            textBox1.Text = "";

            if (_operation == "+")
            {
                textBox1.Text = (_memoryNum + tempNum).ToString();
            }
        }
    }
}

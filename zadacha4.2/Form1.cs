namespace zadacha4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "Список посетителей пуст";
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Visitor v1 = new Visitor("Анна");
            Visitor v2 = new Visitor("Борис");
            Visitor v3 = new Visitor("Виктор");
            listBox1.Items.Add(v1.PrintInfo());
            listBox1.Items.Add(v2.PrintInfo());
            listBox1.Items.Add(v3.PrintInfo());

            label1.Text = Visitor.ShowTotalVisitors();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

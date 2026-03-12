namespace ZJ
{
    public partial class Form1 : Form
    {
        private decimal _total = 0m;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Form2 f2 = new Form2())
            {
                f2.ItemAdded += (item, price) =>
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        listView1.Items.Add(new ListViewItem($"{item} - {price}z³"));
                        _total += price;
                        label2.Text = $"Suma: {_total}z³";
                    }
                };
                f2.ShowDialog(this);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.ShowDialog();
        }
    }
}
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
            using (Form3 f3 = new Form3((decimal delta) =>
            {
                _total += delta;
                label2.Text = $"Suma: {_total}z³";
                if (delta > 0)
                {
                    listView1.Items.Add(new ListViewItem($"Transport +{delta}z³"));
                }
                else if (delta < 0)
                {
                    listView1.Items.Add(new ListViewItem($"Transport {delta}z³"));
                }
            }))
            {
                f3.ShowDialog(this);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (Form4 f4 = new Form4())
            {
                f4.BaseTotal = _total;
                f4.ShowDialog(this);
            }
        }
    }
}
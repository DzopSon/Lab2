using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZJ
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // Ensure first item is selected immediately if items were added in designer
            if (comboBox1.Items.Count > 0 && comboBox1.SelectedIndex == -1)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        // Event raised immediately when "Dodaj" is clicked with a selected value and its price
        public event Action<string, decimal>? ItemAdded;

        private void Form2_Load(object sender, EventArgs e)
        {
            // Also guard against cases where items are added after construction but before load
            if (comboBox1.Items.Count > 0 && comboBox1.SelectedIndex == -1)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // If nothing is selected, select first item (if available)
            if (comboBox1.SelectedItem == null)
            {
                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                }
                else
                {
                    return;
                }
            }

            var selected = comboBox1.SelectedItem?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(selected))
            {
                return;
            }

            // Map selected item to price
            decimal price = selected switch
            {
                "Jedzenie1" => 5m,
                "Jedzenie2" => 6m,
                "Jedzenie3" => 3m,
                _ => 0m
            };

            if (price > 0m)
            {
                ItemAdded?.Invoke(selected, price);
            }

            // Leave the form open (per your request)
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

    }
}
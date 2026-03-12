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
    public partial class Form4 : Form
    {
        private decimal _baseTotal = 0m;
        private decimal _fee = 0m;
        public decimal BaseTotal
        {
            get => _baseTotal;
            set
            {
                _baseTotal = value;
                UpdateTotalLabel();
            }
        }

        public Form4()
        {
            InitializeComponent();

            radioButton1.CheckedChanged += RadioButton_CheckedChanged;
            radioButton2.CheckedChanged += RadioButton_CheckedChanged;
            radioButton3.CheckedChanged += RadioButton_CheckedChanged;
            radioButton4.CheckedChanged += RadioButton_CheckedChanged;

            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked && !radioButton4.Checked)
            {
                radioButton1.Checked = true;
            }

            UpdateFee();
            UpdateTotalLabel();
        }

        private void RadioButton_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateFee();
            UpdateTotalLabel();
        }

        private void UpdateFee()
        {
            if (radioButton2.Checked)
            {
                _fee = 1m;
            }
            else if (radioButton3.Checked)
            {
                _fee = 2m;
            }
            else if (radioButton4.Checked)
            {
                _fee = 3m;
            }
            else
            {
                _fee = 0m;
            }
        }

        private void UpdateTotalLabel()
        {
            decimal totalWithFee = _baseTotal + _fee;
            label1.Text = $"Łączna kwota: {totalWithFee}zł";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
            MessageBox.Show("Zapłacone", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
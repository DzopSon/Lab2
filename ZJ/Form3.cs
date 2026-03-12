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
    public partial class Form3 : Form
    {
        private readonly Action<decimal>? _onAmountChanged;
        private decimal _currentSum = 0m;
        public Form3()
        {
            InitializeComponent();
            WireEvents();
        }
        public Form3(Action<decimal> onAmountChanged)
        {
            InitializeComponent();
            _onAmountChanged = onAmountChanged ?? throw new ArgumentNullException(nameof(onAmountChanged));
            WireEvents();
        }
        private void WireEvents()
        {
            checkBox1.CheckedChanged += CheckBox_CheckedChanged;
            checkBox2.CheckedChanged += CheckBox_CheckedChanged;
            checkBox3.CheckedChanged += CheckBox_CheckedChanged;
            checkBox4.CheckedChanged += CheckBox_CheckedChanged;
        }

        private void CheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox cb)
            {
                return;
            }
            decimal price = cb switch
            {
                var _ when cb == checkBox1 => 5m,
                var _ when cb == checkBox2 => 3m,
                var _ when cb == checkBox3 => 1m,
                var _ when cb == checkBox4 => 0m,
                _ => 0m
            };
            decimal delta = cb.Checked ? price : -price;

            _currentSum += delta;
            _onAmountChanged?.Invoke(delta);
        }
    }
}
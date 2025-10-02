using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InvoiceTotal
{
    public partial class frmSalesTax : Form
    {
        public frmSalesTax()
        {
            InitializeComponent();
        }

        public bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += IsPresent(txtSalesPercent.Text, "PCT");
            errorMessage += IsDecimal(txtSalesPercent.Text, "PCT");
            errorMessage += IsWithinRange(txtSalesPercent.Text, "PCT", 0, 1000000);

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }
        public string IsPresent(string value, string name)
        {
            string msg = "";
            if (value == "")
            {
                msg = $"{name} is a required field.\n";
            }
            return msg;
        }

        public string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = $"{name} must be a valid decimal value.\n";
            }
            return msg;
        }

        public string IsWithinRange(string value, string name, decimal min,
        decimal max)
        {
            string msg = "";
            if (Decimal.TryParse(value, out decimal number))
            {
                if (number < 1 || number > 10)
                {
                    msg = $"{name} must be between {min} and {max}.\n";
                }
            }
            return msg;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                string salesTax = txtSalesPercent.Text;
                Tag = salesTax;
                DialogResult = DialogResult.OK;
            }
        }
    }
}

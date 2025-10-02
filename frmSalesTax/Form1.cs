namespace frmSalesTax
{
    public partial class frmSalesTax : Form
    {
        public frmSalesTax()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            decimal salesTax = Convert.ToDecimal(textBox1.Text);
            Tag = salesTax;
            DialogResult = DialogResult.OK;
        }
    }
}

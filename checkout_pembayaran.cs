using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace checkout_pembayaran
{
    public partial class Form1 : Form
    {
        private decimal total;
        private IFormatProvider? id;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private static void btnCheckout_Click(object sender, EventArgs e)
        {

        }

        private void btnCheckout_Click_1(object sender, EventArgs e)
        {
            string item = txtBarang.Text;
            decimal harga = decimal.Parse(txtHarga.Text);
            int qty = int.Parse(txtJumlah.Text);

            // hitung subtotal
            decimal sub = harga * qty;

            // tambahkan ke list
            lstBelanja.Items.Add($"{item} x{qty} = {sub.ToString("C0", id)}");

            // update total
            total = sub;
            lblTotal.Text = "Total: " + total.ToString("C0", id);

            // reset input
            txtBarang.Clear();
            txtHarga.Clear();
            txtJumlah.Clear();
            txtBarang.Focus();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}

namespace coba_checkout
{
    public partial class Form1 : Form
    {
        int grandTotal = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                string barang = txtBarang.Text;
                int harga = int.Parse(txtHarga.Text);
                int qty = int.Parse(txtQty.Text);

                int total = harga * qty;
                grandTotal += total;

                // Tambahkan ke ListBox (multiline format)
                lstBox.Items.Add($"Barang : {barang}");
                lstBox.Items.Add($"Harga  : {harga}");
                lstBox.Items.Add($"Qty    : {qty}");
                lstBox.Items.Add($"Total  : {total}");
                lstBox.Items.Add("-------------------------");

                // Update label total
                lblTotal.Text = "Total : " + grandTotal.ToString();

                // Clear input
                txtBarang.Clear();
                txtHarga.Clear();
                txtQty.Clear();
            }
            catch
            {
                MessageBox.Show("Masukkan data dengan benar (Harga dan Qty harus angka).");
            }
        }
    }
}

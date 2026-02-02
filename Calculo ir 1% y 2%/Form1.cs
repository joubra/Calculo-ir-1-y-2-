using System.Threading.Tasks.Sources;

namespace Calculo_ir_1__y_2_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculoIr1_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0;
            try
            {
                subtotal = Convert.ToDecimal(txtSubtotal.Text);
            }

            catch
            {
                subtotal = 0;
            }
            decimal iva = 0;


            try
            {
                iva = Convert.ToDecimal(txtIva.Text);
            }
            catch
            {

                iva = 0;
            }
            if ((subtotal <= 0) || (iva <= 0))
            {
                MessageBox.Show("Las cantidades son invalidas ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal netoPagar;

            decimal ir1 = subtotal * 0.01m;
            ir1 = Math.Round(ir1, 2);
            netoPagar = subtotal + iva - ir1;
            txtIr1.Text = ir1.ToString("0.00");
            txtNetoAPagar.Text = netoPagar.ToString("0.00");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0;
            try
            {
                subtotal = Convert.ToDecimal(txtSubtotal.Text);
            }

            catch
            {
                subtotal = 0;
            }
            decimal iva = 0;


            try
            {
                iva = Convert.ToDecimal(txtIva.Text);
            }
            catch
            {

                iva = 0;
            }
            if ((subtotal <= 0) || (iva <= 0))
            {
                MessageBox.Show("Las cantidades son invalidas ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal netoPagar;
            decimal ir2 = Math.Round(subtotal * 0.02m, 2);
            decimal ir1 = subtotal * 0.01m;
            ir1 = Math.Round(ir1, 2);
            netoPagar = subtotal + iva - ir1-ir2;
            txtIr1.Text = ir1.ToString("R");
            txtIr2.Text = ir2.ToString("0.00");
            txtNetoAPagar.Text ="C$"+ netoPagar.ToString("0.00");

        }
    }
}

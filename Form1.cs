namespace A12Arreglos
{
    public partial class Form1 : Form
    {

        int[,] ventas = new int[7, 7];
        int total = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    ventas[i, j] = int.Parse(Microsoft.VisualBasic.Interaction.InputBox("Propocipona la venta"));
                    dgvDatos.Rows[i].Cells[j].Value = ventas[i, j].ToString();
                    total += ventas[i, j];
                }
               
            }
            MessageBox.Show($"La suma de las ventas es: {total}");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvDatos.ColumnCount = 7;
            dgvDatos.RowCount = 7;

            string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };

            for (int i = 0; i < 7; i++)
            {
                dgvDatos.Columns[i].HeaderText = dias[i];
                dgvDatos.Columns[i].Width = 80;

            }

            for (int i = 0; i < 7; i++)
            {
                dgvDatos.Rows[i].HeaderCell.Value = $"Tienda:{i + 1}";
                dgvDatos.Rows[i].Height = 90;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i++)
            {
                int sumaTienda = 0;

                for (int j = 0; j < 7; j++)
                {
                    sumaTienda += ventas[i, j];
                }
                MessageBox.Show($"La suma de la tienda {i+1} es: {sumaTienda/7}"); 
            }
        }
    }
}

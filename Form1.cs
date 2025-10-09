using DemoAlgoritmos.Entidades;

namespace DemoAlgoritmos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // paso 0: condicion de vacio
            if (textBox1.Text.Equals("") || textBox2.Text.Equals(""))
            {
                MessageBox.Show("Debe ingresar un numero");
                return;
            }

            // paso 1: inicializacion de parametros
            int totalValores = Convert.ToInt32(textBox1.Text);
            int valorMuestra = Convert.ToInt32(textBox2.Text);

            // paso 2: declarar clase algoritmo 
            ClasePlanta planta = new ClasePlanta();

            // paso 3: invocar el metodo
            List<int> ListaEnteros = planta.GenerarValores(totalValores);

            // paso 4: llenar grid
            llenarGrid(ListaEnteros);
        }

        public void llenarGrid(List<int> ListaEnteros)
        {
            // paso 0: indicar el numero de columnas
            string numeroColumna1 = "1";
            string numeroColumna2 = "2";

            // paso 1: determinar cantidad de columnas
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add(numeroColumna1, "Id");
            dataGridView1.Columns.Add(numeroColumna2, "Valor");

            // paso 2: recorrer la lista para llenar el grid
            for (int i = 0; i < ListaEnteros.Count; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[Int32.Parse(numeroColumna1) - 1].Value = (i + 1).ToString();
                dataGridView1.Rows[i].Cells[Int32.Parse(numeroColumna2) - 1].Value = ListaEnteros[i].ToString();
            }
        }

        public void DescargaExcel(DataGridView data)
        {
            // paso 1: instalar complemento excel
            Microsoft.Office.Interop.Excel.Application exportarExcel = new Microsoft.Office.Interop.Excel.Application();
            exportarExcel.Application.Workbooks.Add(true);

            int indicaColumna = 0;
            foreach (DataGridViewColumn columna in data.Columns)
            {
                indicaColumna++;
                exportarExcel.Cells[1, indicaColumna] = columna.HeaderText;
            }

            // paso 2: recorrer las filas
            int indiceFila = 0;
            foreach (DataGridViewRow fila in data.Rows)
            {
                indiceFila++;
                indicaColumna = 0;
                foreach (DataGridViewColumn columna in data.Columns)
                {
                    indicaColumna++;
                    exportarExcel.Cells[indiceFila + 1, indicaColumna] = fila.Cells[columna.Name].Value;
                }
            }

            // paso 3: visibilidad
            exportarExcel.Visible = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            DescargaExcel(dataGridView1);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {
            // vacío: sólo para desbloquear el diseñador
        }

    }
}


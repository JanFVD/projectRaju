using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.MarcasDTO;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class MarcaUI : Form
    {
        private readonly IMarcaService marcaService;
        public MarcaUI(IMarcaService marcaService)
        {
            InitializeComponent();
            this.marcaService = marcaService;
        }

        private async void MarcaUI_Load(object sender, EventArgs e)
        {

            var lista = await marcaService.GetAll();
            MostrarDatos(lista);
        }

        private async void MostrarDatos(IEnumerable<MarcaDTO> lista)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Crear columnas y configurarlas
            DataGridViewTextBoxColumn colID = new DataGridViewTextBoxColumn();
            colID.HeaderText = "ID";
            colID.DataPropertyName = "Id";
            colID.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colID.ReadOnly = true;

            DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
            colNombre.HeaderText = "NOMBRE";
            colNombre.DataPropertyName = "Nombre";
            colNombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colNombre.ReadOnly = true;



            // Agregar columnas al DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colNombre });

            // Estilización básica
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkSlateGray;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            dataGridView1.DataSource = lista.ToList();

        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            //Creamos una instancia del formulario detalle de marcas
            MarcaUI_Detalle detalle = new MarcaUI_Detalle(marcaService)
            {
                StartPosition = FormStartPosition.CenterScreen, //Centramos el formulario
                OPERACION = Utilities.Operacion.Insert //Indicamos que la operación es de inserción
            };


            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await marcaService.GetAll();
                MostrarDatos(lista); //Actualizamos el DataGridView
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            MarcaUI_Detalle detalle = new MarcaUI_Detalle(marcaService)
            {
                StartPosition = FormStartPosition.CenterScreen,
                OPERACION = Utilities.Operacion.Update
            };

            if (dataGridView1.SelectedRows.Count > 0)
            {
                detalle.lblID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                detalle.cboNombre.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();

            }

            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await marcaService.GetAll();
                MostrarDatos(lista); //Actualizamos el DataGridView
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var rptaDialog = MessageBox.Show(
                    "Estás seguro de eliminar este registro?",
                    "Aviso",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (rptaDialog == DialogResult.Yes)
                {
                    int id = (int)dataGridView1.CurrentRow.Cells[0].Value;

                    int rpta = await marcaService.Delete(id);

                    if (rpta > 0)
                    {
                        var lista = await marcaService.GetAll();
                        MostrarDatos(lista); //Actualizamos el DataGridView
                    }
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Busqueda(txtSearch.Text);
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                Busqueda(txtSearch.Text);
            }
        }

        private async void Busqueda(string valor)
        {
            var lista = await marcaService.SearchByName(valor);
            MostrarDatos(lista);
        }
    }
}

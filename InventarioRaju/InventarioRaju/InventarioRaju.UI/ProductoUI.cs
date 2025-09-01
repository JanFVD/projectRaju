using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.ProductosDTO;
using InventarioRaju.Application.Services;
using InventarioRaju.Common;

using System.Windows.Forms;

namespace InventarioRaju.UI
{
    public partial class ProductoUI : Form
    {
        private readonly IProductoService productoService;
        private bool status = true;

        public ProductoUI(IProductoService productoService)
        {
            InitializeComponent();
            this.productoService = productoService;
        }

        private async void ProductoUI_Load(object sender, EventArgs e)
        {
            var lista = await productoService.GetAll(status);
            MostrarDatos(lista);
        }

        private async void MostrarDatos(IEnumerable<ProductoDTO> lista)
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


            DataGridViewTextBoxColumn colSerie = new DataGridViewTextBoxColumn();
            colSerie.HeaderText = "SERIE";
            colSerie.DataPropertyName = "Serie";
            colSerie.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            colSerie.ReadOnly = true;


            DataGridViewTextBoxColumn colNombre = new DataGridViewTextBoxColumn();
            colNombre.HeaderText = "NOMBRE";
            colNombre.DataPropertyName = "Nombre";
            colNombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNombre.ReadOnly = true;

            DataGridViewTextBoxColumn colMarcaId = new DataGridViewTextBoxColumn();
            colMarcaId.HeaderText = "MARCA NOMBRE";
            colMarcaId.DataPropertyName = "MarcaNombre";
            colMarcaId.Visible = false;
           

            

            DataGridViewTextBoxColumn colCategoriaId = new DataGridViewTextBoxColumn();
            colCategoriaId.DataPropertyName = "CategoryId";
            colCategoriaId.Visible = false;

            DataGridViewTextBoxColumn colUbicacionId = new DataGridViewTextBoxColumn();
            colUbicacionId.DataPropertyName = "UbicacionId";
            colUbicacionId.Visible = false;


            DataGridViewTextBoxColumn colMedida = new DataGridViewTextBoxColumn();
            colMedida.HeaderText = "MEDIDA";
            colMedida.DataPropertyName = "Medida";
            colMedida.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            colMedida.ReadOnly = true;


            DataGridViewTextBoxColumn colStock = new DataGridViewTextBoxColumn();
            colStock.HeaderText = "STOCK";
            colStock.DataPropertyName = "Stock";
            colStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            colStock.ReadOnly = true;

            DataGridViewTextBoxColumn colEstado = new DataGridViewTextBoxColumn();
            colEstado.HeaderText = "ESTADO";
            colEstado.DataPropertyName = "Status";
            colEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            colEstado.ReadOnly = true;


            // Agregar columnas al DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colSerie, colNombre, colMarcaId, colCategoriaId ,colUbicacionId, colMedida, colStock, colEstado });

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

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            //Creamos una instancia del formulario detalle de categoria
            ProductoUI_Detalle detalle = new ProductoUI_Detalle(productoService)
            {
                StartPosition = FormStartPosition.CenterScreen, //Centramos el formulario
                OPERACION = Utilities.Operacion.Insert //Indicamos que la operación es de inserción
            };

            //Activamos el checkbox de estado
            detalle.chkStatus.Checked = true;

            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await productoService.GetAll(status);
                MostrarDatos(lista); //Actualizamos el DataGridView
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            ProductoUI_Detalle detalle = new ProductoUI_Detalle(productoService)
            {
                StartPosition = FormStartPosition.CenterScreen,
                OPERACION = Utilities.Operacion.Update
            };

            if (dataGridView1.SelectedRows.Count > 0)
            {
                detalle.lblID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                detalle.txtSerie.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                detalle.txtNombre.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                detalle.cboMarca.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                detalle.cboCategoria.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                detalle.cboUbicacion.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                detalle.cboMedida.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
                detalle.txtStock.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
                detalle.chkStatus.Checked = (bool)dataGridView1.CurrentRow.Cells[8].Value;
            }

            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await productoService.GetAll(status);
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

                    int rpta = await productoService.Delete(id);

                    if (rpta > 0)
                    {
                        var lista = await productoService.GetAll(status);
                        MostrarDatos(lista); //Actualizamos el DataGridView
                    }
                }
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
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
            var lista = await productoService.SearchByName(valor);
            MostrarDatos(lista);
        }

        private async void btnStatus_Click(object sender, EventArgs e)
        {
            btnStatus.Text = status ? "Activo" : "Inactivo";

            var lista = await productoService.GetAll(status);
            MostrarDatos(lista);

            status = !status;
        }
    }
}

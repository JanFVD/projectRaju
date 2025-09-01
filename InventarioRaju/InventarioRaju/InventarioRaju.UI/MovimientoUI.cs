using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Application.DTOs.MovimientosDTO;
using InventarioRaju.Application.Services;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class MovimientoUI : Form
    {
        private readonly IMovimientoService movimientoService;
        private bool status = true;

        public MovimientoUI(IMovimientoService movimientoService)
        {
            InitializeComponent();
            this.movimientoService = movimientoService;
        }

        private async void MovimientoUI_Load(object sender, EventArgs e)
        {
            var lista = await movimientoService.GetAll();
            MostrarDatos(lista);
        }

        private async void MostrarDatos(IEnumerable<MovimientoDTO> lista)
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

            DataGridViewTextBoxColumn colFecha = new DataGridViewTextBoxColumn();
            colFecha.HeaderText = "FECHA";
            colFecha.DataPropertyName = "Fecha";
            colFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colFecha.ReadOnly = true;

            DataGridViewTextBoxColumn colTipoMovimiento = new DataGridViewTextBoxColumn();
            colTipoMovimiento.HeaderText = "TIPOMOVIMIENTO";
            colTipoMovimiento.DataPropertyName = "TipoMovimiento";
            colTipoMovimiento.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTipoMovimiento.ReadOnly = true;

            DataGridViewCheckBoxColumn colUsuarioId = new DataGridViewCheckBoxColumn();
            colUsuarioId.HeaderText = "ESTADO";
            colUsuarioId.DataPropertyName = "UsuarioId";
            colUsuarioId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colUsuarioId.ReadOnly = true;


            DataGridViewCheckBoxColumn colSerie = new DataGridViewCheckBoxColumn();
            colSerie.HeaderText = "SERIE";
            colSerie.DataPropertyName = "Serie";
            colSerie.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colSerie.ReadOnly = true;


            DataGridViewCheckBoxColumn colProductoId = new DataGridViewCheckBoxColumn();
            colProductoId.HeaderText = "PRODUCTOID";
            colProductoId.DataPropertyName = "ProductoId";
            colProductoId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colProductoId.ReadOnly = true;


            DataGridViewCheckBoxColumn colCantidad = new DataGridViewCheckBoxColumn();
            colCantidad.HeaderText = "CANTIDAD";
            colCantidad.DataPropertyName = "Cantidad";
            colCantidad.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colCantidad.ReadOnly = true;


            DataGridViewCheckBoxColumn colUbicacionId = new DataGridViewCheckBoxColumn();
            colUbicacionId.HeaderText = "UBICACIONID";
            colUbicacionId.DataPropertyName = "UbicacionId";
            colUbicacionId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colUbicacionId.ReadOnly = true;

            DataGridViewCheckBoxColumn colPrecio = new DataGridViewCheckBoxColumn();
            colPrecio.HeaderText = "PRECIO";
            colPrecio.DataPropertyName = "Precio";
            colPrecio.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colPrecio.ReadOnly = true;

            // Agregar columnas al DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colFecha, colTipoMovimiento, colUsuarioId, colSerie, colProductoId, colCantidad, colUbicacionId, colPrecio });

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
            //Creamos una instancia del formulario detalle de categoria
            MovimientoUI_Detalle detalle = new MovimientoUI_Detalle(movimientoService)
            {
                StartPosition = FormStartPosition.CenterScreen, //Centramos el formulario
                OPERACION = Utilities.Operacion.Insert ////Indicamos que la operación es de inserción
            };



            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await movimientoService.GetAll();
                MostrarDatos(lista.ToList()); //Actualizamos el DataGridView
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            MovimientoUI_Detalle detalle = new MovimientoUI_Detalle(movimientoService)
            {
                StartPosition = FormStartPosition.CenterScreen,
                OPERACION = Utilities.Operacion.Update
            };

            if (dataGridView1.SelectedRows.Count > 0)
            {
                detalle.lblID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                detalle.cboTipoMovi.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                detalle.cboUsuario.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                detalle.txtSerie.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                detalle.cboProducto.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                detalle.txtCantidad.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
                detalle.cboUbicacion.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
                detalle.txtPrecio.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
                detalle.dateTimefecha.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();

            }

            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await movimientoService.GetAll();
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

                    int rpta = await movimientoService.Delete(id);

                    if (rpta > 0)
                    {
                        var lista = await movimientoService.GetAll();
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
            var lista = await movimientoService.SearchByName(valor);
            MostrarDatos(lista);
        }

    }

}

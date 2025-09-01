

using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.EmpleadosDTO;
using InventarioRaju.Common;

namespace InventarioRaju.UI
{
    public partial class EmpleadoUI : Form
    {
        private readonly IEmpleadoService empleadoService;
        private bool status = true;

        public EmpleadoUI(IEmpleadoService empleadoService)
        {
            InitializeComponent();
            this.empleadoService = empleadoService;
        }
        public EmpleadoUI()
        {
            InitializeComponent();
        }

        private async void EmpleadoUI_Load(object sender, EventArgs e)
        {

            var lista = await empleadoService.GetAll(status);
            MostrarDatos(lista);
        }

        private async void MostrarDatos(IEnumerable<EmpleadoDTO> lista)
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

            DataGridViewTextBoxColumn colApellidos = new DataGridViewTextBoxColumn();
            colApellidos.HeaderText = "APELLIDOS";
            colApellidos.DataPropertyName = "Apellidos";
            colApellidos.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colApellidos.ReadOnly = true;

            DataGridViewTextBoxColumn colTelefono = new DataGridViewTextBoxColumn();
            colTelefono.HeaderText = "TELEFONO";
            colTelefono.DataPropertyName = "Telefono";
            colTelefono.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTelefono.ReadOnly = true;

            DataGridViewTextBoxColumn colTipoEmpleado = new DataGridViewTextBoxColumn();
            colTipoEmpleado.HeaderText = "TIPOEMPLEADO";
            colTipoEmpleado.DataPropertyName = "TipoEmpleado";
            colTipoEmpleado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTipoEmpleado.ReadOnly = true;


            DataGridViewTextBoxColumn colFechaInicio = new DataGridViewTextBoxColumn();
            colFechaInicio.HeaderText = "FECHAINICIO";
            colFechaInicio.DataPropertyName = "FechaInicio";
            colFechaInicio.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFechaInicio.ReadOnly = true;

            DataGridViewTextBoxColumn colFechaSalida = new DataGridViewTextBoxColumn();
            colFechaSalida.HeaderText = "FECHASALIDA";
            colFechaSalida.DataPropertyName = "FechaSalida";
            colFechaSalida.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFechaSalida.ReadOnly = true;


            DataGridViewCheckBoxColumn colEstado = new DataGridViewCheckBoxColumn();
            colEstado.HeaderText = "ESTADO";
            colEstado.DataPropertyName = "Status";
            colEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colEstado.ReadOnly = true;

            // Agregar columnas al DataGridView
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colNombre, colApellidos, colTelefono, colTipoEmpleado ,colFechaInicio, colFechaSalida, colEstado });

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
            EmpleadoUI_Detalle detalle = new EmpleadoUI_Detalle(empleadoService)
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
                var lista = await empleadoService.GetAll(status);
                MostrarDatos(lista); //Actualizamos el DataGridView
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            EmpleadoUI_Detalle detalle = new EmpleadoUI_Detalle(empleadoService)
            {
                StartPosition = FormStartPosition.CenterScreen,
                OPERACION = Utilities.Operacion.Update
            };

            if (dataGridView1.SelectedRows.Count > 0)
            {
                detalle.lblID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                detalle.txtNombre.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                detalle.txtApellidos.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                detalle.txtTelefono.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                detalle.cboTipoemple.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                detalle.dtpFechaInicio.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[5].Value);
                detalle.dtpFechaInicio.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells[6].Value);
                detalle.chkStatus.Checked = (bool)dataGridView1.CurrentRow.Cells[7].Value;
            }

            //Mostramos el formulario
            var rpta = detalle.ShowDialog();

            //Si la respuesta es OK
            if (rpta == DialogResult.OK)
            {
                var lista = await empleadoService.GetAll(status);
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

                    int rpta = await empleadoService.Delete(id);

                    if (rpta > 0)
                    {
                        var lista = await empleadoService.GetAll(status);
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
            var lista = await empleadoService.SearchByName(valor);
            MostrarDatos(lista);
        }


        private async void btnStatus_Click(object sender, EventArgs e)
        {
            btnStatus.Text = status ? "Activo" : "Inactivo";

            var lista = await empleadoService.GetAll(status);
            MostrarDatos(lista);

            status = !status;
        }
    }
}

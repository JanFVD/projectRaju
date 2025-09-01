
using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.EmpleadosDTO;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class EmpleadoUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IEmpleadoService empleadoService;
        public EmpleadoUI_Detalle(IEmpleadoService empleadoService)
        {
            InitializeComponent();
            this.empleadoService = empleadoService;
        }

        private async void EmpleadoUI_Detalle_Load(object sender, EventArgs e)
        {
            //llenamos el combo de roles
            cboTipoemple.Items.Add("almacenero");
            cboTipoemple.Items.Add("almacenera");
            cboTipoemple.Items.Add("asist.Almacen 1");
        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await empleadoService.Insert(new EmpleadoDTO
                {
                    Nombre = txtNombre.Text,
                    Apellidos = txtApellidos.Text,
                    Telefono = txtTelefono.Text,
                    TipoEmpleado = cboTipoemple.Text,
                    FechaInicio = dtpFechaInicio.Value,
                    FechaSalida = dtpFechaSalida.Value,
                    Status = chkStatus.Checked
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await empleadoService.Update(new EmpleadoDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = txtNombre.Text,
                    Apellidos= txtApellidos.Text,
                    TipoEmpleado= cboTipoemple.Text,
                    Telefono= txtTelefono.Text,
                    FechaInicio = dtpFechaInicio.Value,
                    FechaSalida = dtpFechaSalida.Value,
                    Status = chkStatus.Checked
                });
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

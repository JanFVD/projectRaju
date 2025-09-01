using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.UsuariosDTO;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class UsuarioUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IUsuarioService usuarioService;
        public UsuarioUI_Detalle(IUsuarioService usuarioService)
        {
            InitializeComponent();
            this.usuarioService = usuarioService;
        }

        private void UsuarioUI_Detalle_Load(object sender, EventArgs e)
        {

        }

        private async void btnOK_Click(object sender, EventArgs e)
        {

            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await usuarioService.Insert(new UsuarioDTO
                {
                    Nombre = txtNombre.Text,
                    Correo = txtCorreo.Text,
                    Contraseña = txtContraseña.Text,
                    Rol = txtRol.Text,
                    Status = chkStatus.Checked,
                    EmpleadoId = Convert.ToInt32(cboEmpleado.SelectedValue)
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await usuarioService.Update(new UsuarioDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = txtNombre.Text,
                    Correo = txtCorreo.Text,
                    Contraseña = txtContraseña.Text,
                    Rol = txtRol.Text,
                    Status = chkStatus.Checked,
                    EmpleadoId = Convert.ToInt32(cboEmpleado.SelectedValue)
                });
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();

        }
    }
}

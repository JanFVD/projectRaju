using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.ProveedoresDTO;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class ProveedorUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IProveedorService proveedorService;
        public ProveedorUI_Detalle(IProveedorService proveedorService)
        {
            InitializeComponent();
            this.proveedorService = proveedorService;
        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await proveedorService.Insert(new ProveedorDTO
                {
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text,
                    Correo = txtCorreo.Text,
                    Direccion = txtDireccion.Text,
                    Status = chkStatus.Checked
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await proveedorService.Update(new ProveedorDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text,
                    Correo = txtCorreo.Text,
                    Direccion = txtDireccion.Text,
                    Status = chkStatus.Checked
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

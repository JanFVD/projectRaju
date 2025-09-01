using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.MovimientosDTO;
using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class MovimientoUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IMovimientoService movimientoService;

        public MovimientoUI_Detalle(IMovimientoService movimientoService)
        {
            InitializeComponent();
            this.movimientoService = movimientoService;
        }

        private void MovimientoUI_Detalle_Load(object sender, EventArgs e)
        {

        }

        private async  void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await movimientoService.Insert(new MovimientoDTO
                {
                    TipoMovimiento = cboTipoMovi.Text,
                    UsuarioId = int.Parse(cboUsuario.Text),
                    Serie= txtSerie.Text,
                    ProductoId = int.Parse(cboProducto.Text),
                    Cantidad = decimal.Parse(txtCantidad.Text),
                    UbicacionId = int.Parse(cboUbicacion.Text),
                    Precio = decimal.Parse(txtPrecio.Text),
                    Fecha = DateTime.Parse(dateTimefecha.Text),
                });

            
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await movimientoService.Update(new MovimientoDTO
                {
                    Id = int.Parse(lblID.Text),
                    TipoMovimiento = cboTipoMovi.Text,
                    UsuarioId = int.Parse(cboUsuario.Text),
                    Serie = txtSerie.Text,
                    ProductoId = int.Parse(cboProducto.Text),
                    Cantidad = decimal.Parse(txtCantidad.Text),
                    UbicacionId = int.Parse(cboUbicacion.Text),
                    Precio = decimal.Parse(txtPrecio.Text),
                    Fecha = DateTime.Parse(dateTimefecha.Text),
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

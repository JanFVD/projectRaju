using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.ProductosDTO;

using InventarioRaju.Common;


namespace InventarioRaju.UI
{
    public partial class ProductoUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IProductoService productoService;
        public ProductoUI_Detalle(IProductoService productoService)
        {
            InitializeComponent();
            this.productoService = productoService;
        }

        private void ProductoUI_Detalle_Load(object sender, EventArgs e)
        {

        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await productoService.Insert(new ProductoDTO
                {
                    Serie = txtSerie.Text,
                    Nombre = txtNombre.Text,
                    MarcaId = Convert.ToInt32(cboMarca.SelectedValue),
                    CategoriaId = Convert.ToInt32(cboCategoria.SelectedValue),
                    UbicacionId = Convert.ToInt32(cboUbicacion.SelectedValue),
                    Medida = Convert.ToInt32(cboMedida.SelectedValue),
                    Stock = int.Parse(txtStock.Text),
                    Status = chkStatus.Checked
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await productoService.Update(new ProductoDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = txtNombre.Text,
                    MarcaId = int.Parse(cboMarca.Text),
                    CategoriaId = int.Parse(cboCategoria.Text),
                    UbicacionId = int.Parse(cboUbicacion.Text),
                    Medida = int.Parse(cboMedida.Text),
                    Stock = int.Parse(txtStock.Text),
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

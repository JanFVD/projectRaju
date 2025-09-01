using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Common;



namespace InventarioRaju.UI
{
    public partial class CategoriaUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private ICategoriaService categoriaService;

        public CategoriaUI_Detalle(ICategoriaService categoriaService)
        {
            InitializeComponent();
            this.categoriaService = categoriaService;
        }


        private void CategoriaUI_Detalle_Load(object sender, EventArgs e)
        {

        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await categoriaService.Insert(new CategoriaDTO
                {
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                    Status = chkStatus.Checked
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await categoriaService.Update(new CategoriaDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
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

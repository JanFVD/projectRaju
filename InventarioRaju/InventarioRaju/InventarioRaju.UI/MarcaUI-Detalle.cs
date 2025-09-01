using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.MarcasDTO;
using InventarioRaju.Common;



namespace InventarioRaju.UI
{
    public partial class MarcaUI_Detalle : Form
    {

        public Utilities.Operacion OPERACION;

        private readonly IMarcaService marcaService;


        public MarcaUI_Detalle(IMarcaService marcaService)
        {
            InitializeComponent();
            this.marcaService = marcaService;
        }

        private void MarcaUI_Detalle_Load(object sender, EventArgs e)
        {
            //llenamos el combo de nombres
            cboNombre.Items.Add("VOLVO");
            cboNombre.Items.Add("ABUS");
            cboNombre.Items.Add("AIRFORCE");
            cboNombre.Items.Add("AJINOMEN");
            cboNombre.Items.Add("ALPHATEC");
            cboNombre.Items.Add("ANSELL");
            cboNombre.Items.Add("ANYPSA");
            cboNombre.Items.Add("ARGOM");
            cboNombre.Items.Add("ARTESCO");
            cboNombre.Items.Add("HILUX");

        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await marcaService.Insert(new MarcaDTO
                {
                    Nombre = cboNombre.Text,

                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await marcaService.Update(new MarcaDTO
                {
                    Id = int.Parse(lblID.Text),
                    Nombre = cboNombre.Text,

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

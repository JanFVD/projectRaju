using InventarioRaju.Application.Contracts;
using InventarioRaju.Application.DTOs.CategoriasDTO;
using InventarioRaju.Application.DTOs.UbicacionesDTO;
using InventarioRaju.Application.Services;
using InventarioRaju.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Linq;


namespace InventarioRaju.UI
{
    public partial class UbicacionUI_Detalle : Form
    {
        public Utilities.Operacion OPERACION;

        private readonly IUbicacionService ubicacionService;

        public UbicacionUI_Detalle(IUbicacionService ubicacionService)
        {
            InitializeComponent();
            this.ubicacionService = ubicacionService;
        }

        private void UbicacionUI_Detalle_Load(object sender, EventArgs e)
        {
            //llenamos el combo de codigo
            cboCodigo.Items.Add("ALMACEN CENTRAL");
            cboCodigo.Items.Add("SUCURSAL 1");
            cboCodigo.Items.Add("ALM 1");
          

            //llenamos el combo de nombre de la ubicacion

            cboNomUbicacion.Items.Add(" E-1 ,F-E ");
            cboNomUbicacion.Items.Add(" E-1 ,F-D ");
            cboNomUbicacion.Items.Add(" E-1 ,F-C ");
            cboNomUbicacion.Items.Add("  E-1 ,F-B -CAJA 1 ");
            cboNomUbicacion.Items.Add("  E-1 ,F-A ");



        }

        private async void btnOK_Click(object sender, EventArgs e)
        {
            if (OPERACION == Utilities.Operacion.Insert)
            {
                //Insertamos los datos de la categoría en la base de datos
                await ubicacionService.Insert(new UbicacionDTO
                {
                    Codigo = cboCodigo.Text,
                    NombreUbicacion= cboNomUbicacion.Text,
                });
            }

            if (OPERACION == Utilities.Operacion.Update)
            {
                await ubicacionService.Update(new UbicacionDTO
                {
                    Id = int.Parse(lblID.Text),
                    Codigo = cboCodigo.Text,
                    NombreUbicacion = cboNomUbicacion.Text,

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

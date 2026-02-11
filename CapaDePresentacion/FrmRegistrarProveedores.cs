using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDeNegocio;

namespace CapaPresentacion
{
    public partial class FrmRegistrarProveedores : Form
    {
        // Banderas para saber qué operación hacer
        public bool IsNuevo = false;
        public bool IsEditar = false;

        public FrmRegistrarProveedores()
        {
            InitializeComponent();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            this.RegresarAtras();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            try
            {
                string rpta = "";
                if (this.txtnombre.Text == string.Empty)
                {
                    MessageBox.Show("Faltan datos obligatorios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (this.IsNuevo)
                    {
                        // Llamamos al método Insertar de CNProveedor
                        rpta = CNProveedor.Insertar(
                            this.txtnombre.Text.Trim(),
                            this.txttelefono.Text.Trim(),
                            this.txtcorreo.Text.Trim(),
                            this.txtdireccion.Text.Trim(),
                            this.txtrfc.Text.Trim()
                        );
                    }
                    else if (this.IsEditar)
                    {
                        // Llamamos al método Editar de CNProveedor
                        rpta = CNProveedor.Editar(
                            Convert.ToInt32(this.txtidproveedor.Text),
                            this.txtnombre.Text.Trim(),
                            this.txttelefono.Text.Trim(),
                            this.txtcorreo.Text.Trim(),
                            this.txtdireccion.Text.Trim(),
                            this.txtrfc.Text.Trim()
                        );
                    }

                    if (rpta.Equals("OK"))
                    {
                        MessageBox.Show("Operación realizada con éxito");
                        this.RegresarAtras();
                    }
                    else
                    {
                        MessageBox.Show("Error: " + rpta);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void RegresarAtras()
        {
            FrmListadoProveedor frm = new FrmListadoProveedor();
            frm.Show();
            this.Close();
        }

        private void FrmRegistrarProveedor_Load(object sender, EventArgs e)
        {

        }
    }
}
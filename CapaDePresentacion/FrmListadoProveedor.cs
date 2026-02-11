using CapaDeNegocio;
using CapaDePresentacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmListadoProveedor : Form
    {
        public FrmListadoProveedor()
        {
            InitializeComponent();
        }

        private void FrmListadoProveedor_Load(object sender, EventArgs e)
        {
            this.Listar();
        }

        // Carga los datos desde la Capa de Negocio
        private void Listar()
        {
            try
            {
                this.dlistado.DataSource = CNProveedor.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar listado: " + ex.Message);
            }
        }

        // Buscar por nombre o RFC
        private void btnbuscar_Click(object sender, EventArgs e)
        {
            if (rbtnnombre.Checked)
            {
                this.dlistado.DataSource = CNProveedor.BuscarNombre(txtbuscar.Text);
            }
            else if (rbtndni.Checked) // Usando el RadioButton de RFC/DNI
            {
                this.dlistado.DataSource = CNProveedor.BuscarRFC(txtbuscar.Text);
            }
        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {
            FrmRegistrarProveedores form = new FrmRegistrarProveedores();
            form.IsNuevo = true;
            form.Show();
            this.Hide();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dlistado.SelectedRows.Count > 0)
            {
                FrmRegistrarProveedores form = new FrmRegistrarProveedores();
                form.IsEditar = true;

                // Pasamos los datos del Grid al Formulario de Registro
                // Importante: Los nombres entre corchetes deben ser IGUALES a los de tu tabla SQL
                form.txtidproveedor.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["id_proveedor"].Value);
                form.txtnombre.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["nombre"].Value);
                form.txttelefono.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["telefono"].Value);
                form.txtcorreo.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["correo"].Value);
                form.txtdireccion.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["direccion"].Value);
                form.txtrfc.Text = Convert.ToString(this.dlistado.CurrentRow.Cells["rfc"].Value);

                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una fila primero", "Sistema Farmacia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult opcion = MessageBox.Show("¿Realmente desea eliminar este proveedor?", "Sistema Farmacia", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (opcion == DialogResult.OK)
                {
                    int id = Convert.ToInt32(this.dlistado.CurrentRow.Cells["id_proveedor"].Value);
                    string rpta = CNProveedor.Eliminar(id);

                    if (rpta.Equals("OK"))
                    {
                        MessageBox.Show("Se eliminó correctamente");
                        this.Listar();
                    }
                    else
                    {
                        MessageBox.Show(rpta);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seleccione un registro para eliminar");
            }
        }
    }
}
using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    // ARCHIVO DE DISEÑO DEL FORMULARIO LISTADO DE CLIENTES
    // Este archivo es generado automáticamente por el diseñador de Windows Forms
    // Contiene la inicialización de todos los componentes visuales del formulario
    partial class FrmListadoProveedor
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FrmListadoProveedor
            // 
            this.ClientSize = new System.Drawing.Size(930, 506);
            this.Name = "FrmListadoProveedor";
            this.Load += new System.EventHandler(this.FrmListadoProveedor_Load);
            this.ResumeLayout(false);

        }

        #endregion

        // CONTROLES DEL FORMULARIO
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtndni;
        private System.Windows.Forms.RadioButton rbtnnombre;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Button btnbuscar;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.DataGridView dlistado;
        private System.Windows.Forms.Button btnnuevo;
        private System.Windows.Forms.Button btneditar;
        private System.Windows.Forms.Button btneliminar;
    }
}
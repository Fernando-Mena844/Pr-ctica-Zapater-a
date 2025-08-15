using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Entidades;
using System.Globalization;

namespace Vistas
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            cargarEspecialidad();
            cargarZapatos();
        }
        //Este método es para los combobox de las pestañas
        private void cargarEspecialidad()
        {
            cmbCategoria.DataSource = null;
            cmbCategoria.DataSource = Categoria.CargarCategoria();
            //displayMember
            cmbCategoria.DisplayMember = "NombreCategoria";
            cmbCategoria.ValueMember = "IdCategoria";
            //SelectedIndex=-1 para que aparezca vacío al cargar el formulario
            cmbCategoria.SelectedIndex = -1;
            //Se hace lo mismo para el combo box de la otra pestaña
            cmbCategoriaActualizada.DataSource = null;
            cmbCategoriaActualizada.DataSource = Categoria.CargarCategoria();
            //displayMember
            cmbCategoriaActualizada.DisplayMember = "NombreCategoria";
            cmbCategoriaActualizada.ValueMember = "IdCategoria";
            //SelectedIndex=-1 para que aparezca vacío al cargar el formulario
            cmbCategoriaActualizada.SelectedIndex = -1;
        }
        private void cargarZapatos()
        {
            dgvRegistrarZapatos.DataSource = null;
            dgvRegistrarZapatos.DataSource = Zapato.CargarZapatos();
            //Para que no se pueda editar el datagridview
            dgvRegistrarZapatos.ReadOnly = true;
            //Para que no se pueda seleccionar la fila completa
            dgvRegistrarZapatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActualizarZapatos.DataSource = null;
            dgvActualizarZapatos.DataSource = Zapato.CargarZapatos();
            //Para que no se pueda editar el datagridview
            dgvActualizarZapatos.ReadOnly = true;
            //Para que no se pueda seleccionar la fila completa
            dgvActualizarZapatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zap = new Zapato();
                zap.NombreZapato = txtNombreZapato.Text;
                zap.Precio = Convert.ToDouble(txtPrecioZapato.Text, CultureInfo.InvariantCulture);
                zap.FechaCreación = dtpFechaRegistro.Value;
                zap.IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);
                zap.ImagenURL = "";
                zap.InsertarZapato();
                cargarZapatos();
                MessageBox.Show("Zapatos registrados exitosamente.", "Datos registrados.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCamposRegistro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar datos" + ex, "Error al registrar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpiarCamposRegistro()
        {
            txtNombreZapato.Text = "";
            txtPrecioZapato.Text = "";
            cmbCategoria.SelectedIndex = -1;
            dtpFechaRegistro.Value = DateTime.Now;
        }
        private void LimpiarCamposActualizar()
        {
            txtZapatoActualizado.Text = "";
            txtPrecioActualizado.Text = "";
            cmbCategoriaActualizada.SelectedIndex = -1;
            dtpRegistroActualizado.Value = DateTime.Now;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Zapato zapatoEliminado = new Zapato();
            int idZapato = Convert.ToInt32(dgvRegistrarZapatos.CurrentRow.Cells[0].Value);
            string registroAEliminar = dgvRegistrarZapatos.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show($"¿Está seguro de eliminar el zapato: {registroAEliminar}?", "Confirmación de eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta==DialogResult.Yes)
            {
                if (zapatoEliminado.EliminarZapato(idZapato)==true)
                {
                    MessageBox.Show("Zapato eliminado exitosamente.", "Eliminación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarZapatos();
                }
            }
            else
            {
                MessageBox.Show("Zapato no eliminado.", "Eliminación no realizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

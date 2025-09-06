using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ControlesAvanzados
{
    public partial class FormCategorias : Form
    {
        private readonly List<Categoria> categorias;

        public FormCategorias(List<Categoria> listaCategorias)
        {
            InitializeComponent();
            categorias = listaCategorias;

            // ENLACE DE EVENTOS:
            this.Load += FormCategorias_Load;
            btnAgregar.Click += btnAgregar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void FormCategorias_Load(object sender, EventArgs e)
        {
            // Propiedades útiles del DGV para eliminar bien
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AutoGenerateColumns = true;

            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = categorias;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe un nombre de categoría.", "Aviso");
                return;
            }

            
            if (categorias.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Esa categoría ya existe.", "Aviso");
                return;
            }

            categorias.Add(new Categoria { Nombre = nombre });
            RefrescarGrid();
            txtNombre.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila para eliminar.", "Aviso");
                return;
            }

            var cat = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
            if (cat != null)
            {
                categorias.Remove(cat);
                RefrescarGrid();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ControlesAvanzados
{
    public partial class FormPlatillos : Form
    {
        private readonly List<Categoria> categorias;
        private readonly List<Platillo> platillos;

        public FormPlatillos(List<Categoria> categoriasExistentes, List<Platillo> listaPlatillos)
        {
            InitializeComponent();
            categorias = categoriasExistentes;
            platillos = listaPlatillos;

            // ENLACE DE EVENTOS:
            this.Load += FormPlatillos_Load;
            btnAgregar.Click += btnAgregar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void FormPlatillos_Load(object sender, EventArgs e)
        {
            dgvPlatillos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlatillos.MultiSelect = false;
            dgvPlatillos.ReadOnly = true;
            dgvPlatillos.AllowUserToAddRows = false;
            dgvPlatillos.AutoGenerateColumns = true;

            cmbCategorias.DataSource = null;
            cmbCategorias.DataSource = categorias;
            cmbCategorias.DisplayMember = "Nombre";

            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvPlatillos.DataSource = null;
            dgvPlatillos.DataSource = platillos;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe el nombre del platillo.", "Aviso");
                return;
            }
            if (cmbCategorias.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una categoría.", "Aviso");
                return;
            }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido (debe ser mayor a 0).", "Aviso");
                return;
            }

            var p = new Platillo
            {
                Nombre = txtNombre.Text.Trim(),
                Categoria = (Categoria)cmbCategorias.SelectedItem,
                Precio = precio
            };
            platillos.Add(p);
            RefrescarGrid();

            txtNombre.Clear();
            txtPrecio.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un platillo para eliminar.", "Aviso");
                return;
            }

            var p = dgvPlatillos.CurrentRow.DataBoundItem as Platillo;
            if (p != null)
            {
                platillos.Remove(p);
                RefrescarGrid();
            }
        }
    }
}

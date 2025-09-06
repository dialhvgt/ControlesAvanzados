using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ControlesAvanzados
{
    public partial class FormOrdenes : Form
    {
        private readonly List<Categoria> categorias;
        private readonly List<Platillo> platillos;
        private readonly Orden orden = new Orden();

        public FormOrdenes(List<Categoria> cats, List<Platillo> plats)
        {
            InitializeComponent();
            categorias = cats;
            platillos = plats;

            this.Load += FormOrdenes_Load;
            cmbCategorias.SelectedIndexChanged += cmbCategorias_SelectedIndexChanged;
            btnAgregar.Click += btnAgregar_Click;
        }

        private void FormOrdenes_Load(object sender, EventArgs e)
        {
            dgvOrden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrden.MultiSelect = false;
            dgvOrden.ReadOnly = true;
            dgvOrden.AllowUserToAddRows = false;
            dgvOrden.AutoGenerateColumns = true;

            cmbCategorias.DataSource = null;
            cmbCategorias.DataSource = categorias;
            cmbCategorias.DisplayMember = "Nombre";

            lblTotal.Text = "Total: Q0.00";


            if (cmbCategorias.Items.Count > 0)
                cmbCategorias.SelectedIndex = 0;
        }

        private void cmbCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cat = cmbCategorias.SelectedItem as Categoria;
            if (cat == null) return;

            var lista = platillos.Where(p => p.Categoria == cat).ToList();
            lstPlatillos.DataSource = null;
            lstPlatillos.DataSource = lista;
            lstPlatillos.DisplayMember = "Nombre";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var plat = lstPlatillos.SelectedItem as Platillo;
            if (plat == null)
            {
                MessageBox.Show("Selecciona un platillo de la lista.", "Aviso");
                return;
            }


            var existente = orden.Detalles.FirstOrDefault(d => d.Platillo == plat);
            if (existente != null)
            {
                existente.Cantidad += 1;
            }
            else
            {
                orden.Detalles.Add(new DetalleOrden { Platillo = plat, Cantidad = 1 });
            }

            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            dgvOrden.DataSource = null;
            dgvOrden.DataSource = orden.Detalles.Select(d => new
            {
                Platillo = d.Platillo.Nombre,
                d.Cantidad,
                Precio = d.Platillo.Precio,
                d.Subtotal
            }).ToList();

            lblTotal.Text = "Total: Q" + orden.Total.ToString("0.00");
        }

  
    }
}

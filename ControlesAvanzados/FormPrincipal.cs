using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ControlesAvanzados
{
    public partial class FormPrincipal : Form
    {
        private List<Categoria> categorias = new List<Categoria>();
        private List<Platillo> platillos = new List<Platillo>();

        public FormPrincipal()
        {
            InitializeComponent();

            // ENLACE DE EVENTOS AQUÍ:
            this.Load += FormPrincipal_Load;
            btnCategorias.Click += btnCategorias_Click;
            btnPlatillos.Click += btnPlatillos_Click;
            btnOrdenes.Click += btnOrdenes_Click;
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            categorias.Add(new Categoria { Nombre = "Entradas" });
            categorias.Add(new Categoria { Nombre = "Principales" });
            categorias.Add(new Categoria { Nombre = "Postres" });
            categorias.Add(new Categoria { Nombre = "Bebidas" });
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            var frm = new FormCategorias(categorias);
            frm.ShowDialog();
        }

        private void btnPlatillos_Click(object sender, EventArgs e)
        {
            var frm = new FormPlatillos(categorias, platillos);
            frm.ShowDialog();
        }

        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            var frm = new FormOrdenes(categorias, platillos);
            frm.ShowDialog();
        }
    }
}

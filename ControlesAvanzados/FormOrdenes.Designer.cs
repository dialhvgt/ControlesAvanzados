namespace ControlesAvanzados
{
    partial class FormOrdenes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbCategorias = new ComboBox();
            lstPlatillos = new ListBox();
            dgvOrden = new DataGridView();
            lblTotal = new Label();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrden).BeginInit();
            SuspendLayout();
            // 
            // cmbCategorias
            // 
            cmbCategorias.FormattingEnabled = true;
            cmbCategorias.Location = new Point(39, 204);
            cmbCategorias.Name = "cmbCategorias";
            cmbCategorias.Size = new Size(215, 28);
            cmbCategorias.TabIndex = 0;
            cmbCategorias.SelectedIndexChanged += cmbCategorias_SelectedIndexChanged;
            // 
            // lstPlatillos
            // 
            lstPlatillos.FormattingEnabled = true;
            lstPlatillos.Location = new Point(39, 238);
            lstPlatillos.Name = "lstPlatillos";
            lstPlatillos.Size = new Size(215, 24);
            lstPlatillos.TabIndex = 1;
            // 
            // dgvOrden
            // 
            dgvOrden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrden.Location = new Point(39, 12);
            dgvOrden.Name = "dgvOrden";
            dgvOrden.RowHeadersWidth = 51;
            dgvOrden.Size = new Size(465, 186);
            dgvOrden.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(101, 291);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(87, 20);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total: Q0.00";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(292, 204);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(159, 97);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar al pedido";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // FormOrdenes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 359);
            Controls.Add(btnAgregar);
            Controls.Add(lblTotal);
            Controls.Add(dgvOrden);
            Controls.Add(lstPlatillos);
            Controls.Add(cmbCategorias);
            Name = "FormOrdenes";
            Text = "FormOrdenes";
            ((System.ComponentModel.ISupportInitialize)dgvOrden).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCategorias;
        private ListBox lstPlatillos;
        private DataGridView dgvOrden;
        private Label lblTotal;
        private Button btnAgregar;
    }
}
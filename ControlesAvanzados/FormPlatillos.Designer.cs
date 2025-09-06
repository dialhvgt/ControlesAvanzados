namespace ControlesAvanzados
{
    partial class FormPlatillos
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
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            dgvPlatillos = new DataGridView();
            btnAgregar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).BeginInit();
            SuspendLayout();
            // 
            // cmbCategorias
            // 
            cmbCategorias.FormattingEnabled = true;
            cmbCategorias.Location = new Point(316, 266);
            cmbCategorias.Name = "cmbCategorias";
            cmbCategorias.Size = new Size(214, 28);
            cmbCategorias.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(188, 311);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(213, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(452, 311);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(213, 27);
            txtPrecio.TabIndex = 2;
            // 
            // dgvPlatillos
            // 
            dgvPlatillos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlatillos.Location = new Point(12, 12);
            dgvPlatillos.Name = "dgvPlatillos";
            dgvPlatillos.RowHeadersWidth = 51;
            dgvPlatillos.Size = new Size(776, 170);
            dgvPlatillos.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(175, 364);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(243, 56);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(424, 362);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(241, 58);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FormPlatillos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPlatillos);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(cmbCategorias);
            Name = "FormPlatillos";
            Text = "FormPlatillos";
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCategorias;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private DataGridView dgvPlatillos;
        private Button btnAgregar;
        private Button btnEliminar;
    }
}
namespace ControlesAvanzados
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCategorias = new Button();
            btnPlatillos = new Button();
            btnOrdenes = new Button();
            SuspendLayout();
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(49, 15);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(216, 72);
            btnCategorias.TabIndex = 0;
            btnCategorias.Text = "Categorias";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;
            // 
            // btnPlatillos
            // 
            btnPlatillos.Location = new Point(49, 93);
            btnPlatillos.Name = "btnPlatillos";
            btnPlatillos.Size = new Size(216, 72);
            btnPlatillos.TabIndex = 1;
            btnPlatillos.Text = "Platillos";
            btnPlatillos.UseVisualStyleBackColor = true;
            btnPlatillos.Click += btnPlatillos_Click;
            // 
            // btnOrdenes
            // 
            btnOrdenes.Location = new Point(49, 171);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(216, 70);
            btnOrdenes.TabIndex = 2;
            btnOrdenes.Text = "Ordenes";
            btnOrdenes.UseVisualStyleBackColor = true;
            btnOrdenes.Click += btnOrdenes_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(324, 284);
            Controls.Add(btnOrdenes);
            Controls.Add(btnPlatillos);
            Controls.Add(btnCategorias);
            Name = "FormPrincipal";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCategorias;
        private Button btnPlatillos;
        private Button btnOrdenes;
    }
}

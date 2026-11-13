namespace AlmacenTurco.Desktop.Forms
{
    partial class FrmFacturacion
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
            gpDatosVenta = new GroupBox();
            btnQuitar = new Button();
            btnAgregar = new Button();
            lblPrecioStock = new Label();
            numCantidad = new NumericUpDown();
            label3 = new Label();
            cmbArticulos = new ComboBox();
            cmbClientes = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDetalle = new DataGridView();
            panel1 = new Panel();
            btnLimpiar = new Button();
            btnFacturar = new Button();
            lblTotal = new Label();
            gpDatosVenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // gpDatosVenta
            // 
            gpDatosVenta.Controls.Add(btnQuitar);
            gpDatosVenta.Controls.Add(btnAgregar);
            gpDatosVenta.Controls.Add(lblPrecioStock);
            gpDatosVenta.Controls.Add(numCantidad);
            gpDatosVenta.Controls.Add(label3);
            gpDatosVenta.Controls.Add(cmbArticulos);
            gpDatosVenta.Controls.Add(cmbClientes);
            gpDatosVenta.Controls.Add(label2);
            gpDatosVenta.Controls.Add(label1);
            gpDatosVenta.Location = new Point(12, 12);
            gpDatosVenta.Name = "gpDatosVenta";
            gpDatosVenta.Size = new Size(664, 128);
            gpDatosVenta.TabIndex = 0;
            gpDatosVenta.TabStop = false;
            gpDatosVenta.Text = "Datos Venta";
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(518, 61);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(136, 23);
            btnQuitar.TabIndex = 8;
            btnQuitar.Text = "Quitar Seleccionado";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(517, 29);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(137, 23);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lblPrecioStock
            // 
            lblPrecioStock.AutoSize = true;
            lblPrecioStock.Location = new Point(74, 93);
            lblPrecioStock.Name = "lblPrecioStock";
            lblPrecioStock.Size = new Size(181, 15);
            lblPrecioStock.TabIndex = 6;
            lblPrecioStock.Text = "Precio: $0.00 | Stock disponible: 0";
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(378, 67);
            numCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(93, 23);
            numCantidad.TabIndex = 5;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(334, 70);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 4;
            label3.Text = "Cant: ";
            // 
            // cmbArticulos
            // 
            cmbArticulos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArticulos.FormattingEnabled = true;
            cmbArticulos.Location = new Point(74, 67);
            cmbArticulos.Name = "cmbArticulos";
            cmbArticulos.Size = new Size(218, 23);
            cmbArticulos.TabIndex = 3;
            cmbArticulos.SelectedIndexChanged += cmbArticulos_SelectedIndexChanged;
            // 
            // cmbClientes
            // 
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientes.FormattingEnabled = true;
            cmbClientes.Location = new Point(74, 29);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.Size = new Size(397, 23);
            cmbClientes.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 70);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "Artículo: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 32);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "Cliente: ";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDetalle);
            groupBox2.Location = new Point(12, 146);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(664, 235);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detalle de la Factura";
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(6, 22);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(648, 207);
            dgvDetalle.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnFacturar);
            panel1.Controls.Add(lblTotal);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 387);
            panel1.Name = "panel1";
            panel1.Size = new Size(688, 63);
            panel1.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(12, 16);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(137, 30);
            btnLimpiar.TabIndex = 2;
            btnLimpiar.Text = "Nueva Factura";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnFacturar
            // 
            btnFacturar.Location = new Point(539, 16);
            btnFacturar.Name = "btnFacturar";
            btnFacturar.Size = new Size(137, 27);
            btnFacturar.TabIndex = 1;
            btnFacturar.Text = "Generar Factura";
            btnFacturar.UseVisualStyleBackColor = true;
            btnFacturar.Click += btnFacturar_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(221, 16);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(246, 30);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "TOTAL A PAGAR: $ 0.00";
            // 
            // FrmFacturacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 450);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(gpDatosVenta);
            Name = "FrmFacturacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Facturación - Almacén Turco";
            Load += FrmFacturacion_Load;
            gpDatosVenta.ResumeLayout(false);
            gpDatosVenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gpDatosVenta;
        private NumericUpDown numCantidad;
        private Label label3;
        private ComboBox cmbArticulos;
        private ComboBox cmbClientes;
        private Label label2;
        private Label label1;
        private Button btnQuitar;
        private Button btnAgregar;
        private Label lblPrecioStock;
        private GroupBox groupBox2;
        private DataGridView dgvDetalle;
        private Panel panel1;
        private Label lblTotal;
        private Button btnLimpiar;
        private Button btnFacturar;
    }
}
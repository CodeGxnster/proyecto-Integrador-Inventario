#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmProductos
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblBuscar = null!;
    private TextBox txtBusqueda = null!;
    private Label lblCategoriaFiltro = null!;
    private ComboBox cmbFiltroCategoria = null!;
    private Button btnBuscar = null!;
    private Button btnLimpiarFiltros = null!;
    private DataGridView dgvProductos = null!;
    private Label lblNombreProducto = null!;
    private TextBox txtNombreProducto = null!;
    private Label lblCategoriaEditor = null!;
    private ComboBox cmbCategoriaEditor = null!;
    private Label lblPrecio = null!;
    private NumericUpDown numPrecio = null!;
    private Label lblStock = null!;
    private NumericUpDown numStock = null!;
    private Label lblModo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnAjustar = null!;
    private Button btnEliminar = null!;
    private Button btnCerrar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        lblBuscar = new Label();
        txtBusqueda = new TextBox();
        lblCategoriaFiltro = new Label();
        cmbFiltroCategoria = new ComboBox();
        btnBuscar = new Button();
        btnLimpiarFiltros = new Button();
        dgvProductos = new DataGridView();
        lblNombreProducto = new Label();
        txtNombreProducto = new TextBox();
        lblCategoriaEditor = new Label();
        cmbCategoriaEditor = new ComboBox();
        lblPrecio = new Label();
        numPrecio = new NumericUpDown();
        lblStock = new Label();
        numStock = new NumericUpDown();
        lblModo = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnAjustar = new Button();
        btnEliminar = new Button();
        btnCerrar = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
        SuspendLayout();

        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(20, 20);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(42, 15);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar";

        txtBusqueda.Location = new Point(90, 17);
        txtBusqueda.Name = "txtBusqueda";
        txtBusqueda.PlaceholderText = "Nombre del producto";
        txtBusqueda.Size = new Size(250, 23);
        txtBusqueda.TabIndex = 1;

        lblCategoriaFiltro.AutoSize = true;
        lblCategoriaFiltro.Location = new Point(370, 20);
        lblCategoriaFiltro.Name = "lblCategoriaFiltro";
        lblCategoriaFiltro.Size = new Size(58, 15);
        lblCategoriaFiltro.TabIndex = 2;
        lblCategoriaFiltro.Text = "Categoría";

        cmbFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltroCategoria.Location = new Point(450, 17);
        cmbFiltroCategoria.Name = "cmbFiltroCategoria";
        cmbFiltroCategoria.Size = new Size(220, 23);
        cmbFiltroCategoria.TabIndex = 3;

        btnBuscar.Location = new Point(690, 16);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(85, 26);
        btnBuscar.TabIndex = 4;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;

        btnLimpiarFiltros.Location = new Point(785, 16);
        btnLimpiarFiltros.Name = "btnLimpiarFiltros";
        btnLimpiarFiltros.Size = new Size(110, 26);
        btnLimpiarFiltros.TabIndex = 5;
        btnLimpiarFiltros.Text = "Limpiar filtros";
        btnLimpiarFiltros.UseVisualStyleBackColor = true;
        btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;

        dgvProductos.AllowUserToAddRows = false;
        dgvProductos.AllowUserToDeleteRows = false;
        dgvProductos.AllowUserToResizeRows = false;
        dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvProductos.AutoGenerateColumns = false;
        dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProductos.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Código",
                DataPropertyName = "Id",
                Width = 65,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                DataPropertyName = "Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCategoria",
                HeaderText = "Categoría",
                DataPropertyName = "CategoryName",
                Width = 170,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colPrecio",
                HeaderText = "Precio",
                DataPropertyName = "Price",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colStock",
                HeaderText = "Existencia",
                DataPropertyName = "Stock",
                Width = 90,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                Width = 130,
                ReadOnly = true
            }
        });
        dgvProductos.Location = new Point(20, 55);
        dgvProductos.MultiSelect = false;
        dgvProductos.Name = "dgvProductos";
        dgvProductos.ReadOnly = true;
        dgvProductos.RowHeadersVisible = false;
        dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProductos.Size = new Size(1040, 260);
        dgvProductos.TabIndex = 6;
        dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;

        lblNombreProducto.AutoSize = true;
        lblNombreProducto.Location = new Point(20, 335);
        lblNombreProducto.Name = "lblNombreProducto";
        lblNombreProducto.Size = new Size(54, 15);
        lblNombreProducto.TabIndex = 7;
        lblNombreProducto.Text = "Nombre";

        txtNombreProducto.Location = new Point(90, 332);
        txtNombreProducto.MaxLength = 150;
        txtNombreProducto.Name = "txtNombreProducto";
        txtNombreProducto.Size = new Size(250, 23);
        txtNombreProducto.TabIndex = 8;

        lblCategoriaEditor.AutoSize = true;
        lblCategoriaEditor.Location = new Point(370, 335);
        lblCategoriaEditor.Name = "lblCategoriaEditor";
        lblCategoriaEditor.Size = new Size(58, 15);
        lblCategoriaEditor.TabIndex = 9;
        lblCategoriaEditor.Text = "Categoría";

        cmbCategoriaEditor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoriaEditor.Location = new Point(450, 332);
        cmbCategoriaEditor.Name = "cmbCategoriaEditor";
        cmbCategoriaEditor.Size = new Size(180, 23);
        cmbCategoriaEditor.TabIndex = 10;

        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(660, 335);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(40, 15);
        lblPrecio.TabIndex = 11;
        lblPrecio.Text = "Precio";

        numPrecio.DecimalPlaces = 2;
        numPrecio.Location = new Point(720, 332);
        numPrecio.Maximum = 1000000M;
        numPrecio.Minimum = 0M;
        numPrecio.Name = "numPrecio";
        numPrecio.Size = new Size(110, 23);
        numPrecio.TabIndex = 12;
        numPrecio.ThousandsSeparator = true;

        lblStock.AutoSize = true;
        lblStock.Location = new Point(860, 335);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(58, 15);
        lblStock.TabIndex = 13;
        lblStock.Text = "Existencia";

        numStock.Location = new Point(930, 332);
        numStock.Maximum = 1000000M;
        numStock.Minimum = 0M;
        numStock.Name = "numStock";
        numStock.Size = new Size(90, 23);
        numStock.TabIndex = 14;

        lblModo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblModo.Location = new Point(20, 425);
        lblModo.Name = "lblModo";
        lblModo.Size = new Size(700, 20);
        lblModo.TabIndex = 15;
        lblModo.Text = "Modo administración";

        btnNuevo.Location = new Point(20, 380);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(90, 30);
        btnNuevo.TabIndex = 16;
        btnNuevo.Text = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(120, 380);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(90, 30);
        btnGuardar.TabIndex = 17;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;

        btnAjustar.Location = new Point(220, 380);
        btnAjustar.Name = "btnAjustar";
        btnAjustar.Size = new Size(130, 30);
        btnAjustar.TabIndex = 18;
        btnAjustar.Text = "Ajustar existencia";
        btnAjustar.UseVisualStyleBackColor = true;
        btnAjustar.Click += btnAjustar_Click;

        btnEliminar.Location = new Point(360, 380);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(90, 30);
        btnEliminar.TabIndex = 19;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;

        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrar.Location = new Point(970, 380);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(90, 30);
        btnCerrar.TabIndex = 20;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 470);
        Controls.Add(btnCerrar);
        Controls.Add(btnEliminar);
        Controls.Add(btnAjustar);
        Controls.Add(btnGuardar);
        Controls.Add(btnNuevo);
        Controls.Add(lblModo);
        Controls.Add(numStock);
        Controls.Add(lblStock);
        Controls.Add(numPrecio);
        Controls.Add(lblPrecio);
        Controls.Add(cmbCategoriaEditor);
        Controls.Add(lblCategoriaEditor);
        Controls.Add(txtNombreProducto);
        Controls.Add(lblNombreProducto);
        Controls.Add(dgvProductos);
        Controls.Add(btnLimpiarFiltros);
        Controls.Add(btnBuscar);
        Controls.Add(cmbFiltroCategoria);
        Controls.Add(lblCategoriaFiltro);
        Controls.Add(txtBusqueda);
        Controls.Add(lblBuscar);
        MinimumSize = new Size(920, 500);
        Name = "FrmProductos";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Productos";
        Shown += FrmProductos_Shown;

        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
        ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

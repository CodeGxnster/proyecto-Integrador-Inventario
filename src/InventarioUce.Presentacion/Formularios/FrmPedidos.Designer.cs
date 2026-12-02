#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmPedidos
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblClienteFiltro = null!;
    private ComboBox cmbClienteFiltro = null!;
    private Label lblDesde = null!;
    private DateTimePicker dtpDesde = null!;
    private Label lblHasta = null!;
    private DateTimePicker dtpHasta = null!;
    private Button btnBuscar = null!;
    private DataGridView dgvPedidos = null!;
    private Label lblClienteEditor = null!;
    private ComboBox cmbClienteEditor = null!;
    private Label lblFecha = null!;
    private DateTimePicker dtpFecha = null!;
    private Label lblModo = null!;
    private Label lblProducto = null!;
    private ComboBox cmbProducto = null!;
    private Label lblCantidad = null!;
    private NumericUpDown numCantidad = null!;
    private Button btnAgregarLinea = null!;
    private Button btnQuitarLinea = null!;
    private DataGridView dgvLineas = null!;
    private Label lblTotal = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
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

        lblClienteFiltro = new Label();
        cmbClienteFiltro = new ComboBox();
        lblDesde = new Label();
        dtpDesde = new DateTimePicker();
        lblHasta = new Label();
        dtpHasta = new DateTimePicker();
        btnBuscar = new Button();
        dgvPedidos = new DataGridView();
        lblClienteEditor = new Label();
        cmbClienteEditor = new ComboBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblModo = new Label();
        lblProducto = new Label();
        cmbProducto = new ComboBox();
        lblCantidad = new Label();
        numCantidad = new NumericUpDown();
        btnAgregarLinea = new Button();
        btnQuitarLinea = new Button();
        dgvLineas = new DataGridView();
        lblTotal = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        btnCerrar = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).BeginInit();
        SuspendLayout();

        lblClienteFiltro.AutoSize = true;
        lblClienteFiltro.Location = new Point(20, 20);
        lblClienteFiltro.Name = "lblClienteFiltro";
        lblClienteFiltro.Size = new Size(44, 15);
        lblClienteFiltro.TabIndex = 0;
        lblClienteFiltro.Text = "Cliente";

        cmbClienteFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbClienteFiltro.Location = new Point(100, 17);
        cmbClienteFiltro.Name = "cmbClienteFiltro";
        cmbClienteFiltro.Size = new Size(220, 23);
        cmbClienteFiltro.TabIndex = 1;

        lblDesde.AutoSize = true;
        lblDesde.Location = new Point(340, 20);
        lblDesde.Name = "lblDesde";
        lblDesde.Size = new Size(40, 15);
        lblDesde.TabIndex = 2;
        lblDesde.Text = "Desde";

        dtpDesde.Checked = false;
        dtpDesde.Format = DateTimePickerFormat.Short;
        dtpDesde.Location = new Point(410, 17);
        dtpDesde.Name = "dtpDesde";
        dtpDesde.ShowCheckBox = true;
        dtpDesde.Size = new Size(130, 23);
        dtpDesde.TabIndex = 3;

        lblHasta.AutoSize = true;
        lblHasta.Location = new Point(560, 20);
        lblHasta.Name = "lblHasta";
        lblHasta.Size = new Size(37, 15);
        lblHasta.TabIndex = 4;
        lblHasta.Text = "Hasta";

        dtpHasta.Checked = false;
        dtpHasta.Format = DateTimePickerFormat.Short;
        dtpHasta.Location = new Point(620, 17);
        dtpHasta.Name = "dtpHasta";
        dtpHasta.ShowCheckBox = true;
        dtpHasta.Size = new Size(130, 23);
        dtpHasta.TabIndex = 5;

        btnBuscar.Location = new Point(770, 16);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(85, 26);
        btnBuscar.TabIndex = 6;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;

        dgvPedidos.AllowUserToAddRows = false;
        dgvPedidos.AllowUserToDeleteRows = false;
        dgvPedidos.AllowUserToResizeRows = false;
        dgvPedidos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvPedidos.AutoGenerateColumns = false;
        dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPedidos.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Pedido",
                DataPropertyName = "Id",
                Width = 70,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                DataPropertyName = "OrderDate",
                Width = 130,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCliente",
                HeaderText = "Cliente",
                DataPropertyName = "CustomerName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colDocumento",
                HeaderText = "Documento",
                DataPropertyName = "CustomerDocument",
                Width = 110,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colUsuario",
                HeaderText = "Usuario",
                DataPropertyName = "UserName",
                Width = 150,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colLineas",
                HeaderText = "Líneas",
                DataPropertyName = "CantidadLineas",
                Width = 70,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Total",
                DataPropertyName = "Total",
                Width = 110,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            }
        });
        dgvPedidos.Location = new Point(20, 50);
        dgvPedidos.MultiSelect = false;
        dgvPedidos.Name = "dgvPedidos";
        dgvPedidos.ReadOnly = true;
        dgvPedidos.RowHeadersVisible = false;
        dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPedidos.Size = new Size(1080, 200);
        dgvPedidos.TabIndex = 7;
        dgvPedidos.SelectionChanged += dgvPedidos_SelectionChanged;

        lblClienteEditor.AutoSize = true;
        lblClienteEditor.Location = new Point(20, 270);
        lblClienteEditor.Name = "lblClienteEditor";
        lblClienteEditor.Size = new Size(44, 15);
        lblClienteEditor.TabIndex = 8;
        lblClienteEditor.Text = "Cliente";

        cmbClienteEditor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbClienteEditor.Location = new Point(100, 267);
        cmbClienteEditor.Name = "cmbClienteEditor";
        cmbClienteEditor.Size = new Size(220, 23);
        cmbClienteEditor.TabIndex = 9;

        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(340, 270);
        lblFecha.Name = "lblFecha";
        lblFecha.Size = new Size(38, 15);
        lblFecha.TabIndex = 10;
        lblFecha.Text = "Fecha";

        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.Location = new Point(410, 267);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(130, 23);
        dtpFecha.TabIndex = 11;

        lblModo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblModo.Location = new Point(580, 272);
        lblModo.Name = "lblModo";
        lblModo.Size = new Size(520, 20);
        lblModo.TabIndex = 12;
        lblModo.Text = "Puede crear, editar y eliminar pedidos.";

        lblProducto.AutoSize = true;
        lblProducto.Location = new Point(20, 310);
        lblProducto.Name = "lblProducto";
        lblProducto.Size = new Size(56, 15);
        lblProducto.TabIndex = 13;
        lblProducto.Text = "Producto";

        cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProducto.Location = new Point(100, 307);
        cmbProducto.Name = "cmbProducto";
        cmbProducto.Size = new Size(350, 23);
        cmbProducto.TabIndex = 14;

        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(470, 310);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(55, 15);
        lblCantidad.TabIndex = 15;
        lblCantidad.Text = "Cantidad";

        numCantidad.Location = new Point(550, 307);
        numCantidad.Maximum = 1000000M;
        numCantidad.Minimum = 1M;
        numCantidad.Name = "numCantidad";
        numCantidad.Size = new Size(80, 23);
        numCantidad.TabIndex = 16;
        numCantidad.Value = 1M;

        btnAgregarLinea.Location = new Point(650, 305);
        btnAgregarLinea.Name = "btnAgregarLinea";
        btnAgregarLinea.Size = new Size(110, 28);
        btnAgregarLinea.TabIndex = 17;
        btnAgregarLinea.Text = "Agregar línea";
        btnAgregarLinea.UseVisualStyleBackColor = true;
        btnAgregarLinea.Click += btnAgregarLinea_Click;

        btnQuitarLinea.Location = new Point(770, 305);
        btnQuitarLinea.Name = "btnQuitarLinea";
        btnQuitarLinea.Size = new Size(110, 28);
        btnQuitarLinea.TabIndex = 18;
        btnQuitarLinea.Text = "Quitar línea";
        btnQuitarLinea.UseVisualStyleBackColor = true;
        btnQuitarLinea.Click += btnQuitarLinea_Click;

        dgvLineas.AllowUserToAddRows = false;
        dgvLineas.AllowUserToDeleteRows = false;
        dgvLineas.AllowUserToResizeRows = false;
        dgvLineas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvLineas.AutoGenerateColumns = false;
        dgvLineas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLineas.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                Name = "colProducto",
                HeaderText = "Producto",
                DataPropertyName = "ProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colCantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Quantity",
                Width = 90,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colPrecio",
                HeaderText = "Precio",
                DataPropertyName = "UnitPrice",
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
                Name = "colSubtotal",
                HeaderText = "Subtotal",
                Width = 110,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            }
        });
        dgvLineas.Location = new Point(20, 345);
        dgvLineas.MultiSelect = false;
        dgvLineas.Name = "dgvLineas";
        dgvLineas.ReadOnly = true;
        dgvLineas.RowHeadersVisible = false;
        dgvLineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLineas.Size = new Size(1080, 150);
        dgvLineas.TabIndex = 19;

        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTotal.Location = new Point(20, 510);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(120, 21);
        lblTotal.TabIndex = 20;
        lblTotal.Text = "Total: 0.00";

        btnNuevo.Location = new Point(20, 545);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(110, 30);
        btnNuevo.TabIndex = 21;
        btnNuevo.Text = "Nuevo pedido";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(140, 545);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(110, 30);
        btnGuardar.TabIndex = 22;
        btnGuardar.Text = "Guardar pedido";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;

        btnEliminar.Location = new Point(260, 545);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(110, 30);
        btnEliminar.TabIndex = 23;
        btnEliminar.Text = "Eliminar pedido";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;

        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrar.Location = new Point(990, 545);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(110, 30);
        btnCerrar.TabIndex = 24;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 595);
        Controls.Add(btnCerrar);
        Controls.Add(btnEliminar);
        Controls.Add(btnGuardar);
        Controls.Add(btnNuevo);
        Controls.Add(lblTotal);
        Controls.Add(dgvLineas);
        Controls.Add(btnQuitarLinea);
        Controls.Add(btnAgregarLinea);
        Controls.Add(numCantidad);
        Controls.Add(lblCantidad);
        Controls.Add(cmbProducto);
        Controls.Add(lblProducto);
        Controls.Add(lblModo);
        Controls.Add(dtpFecha);
        Controls.Add(lblFecha);
        Controls.Add(cmbClienteEditor);
        Controls.Add(lblClienteEditor);
        Controls.Add(dgvPedidos);
        Controls.Add(btnBuscar);
        Controls.Add(dtpHasta);
        Controls.Add(lblHasta);
        Controls.Add(dtpDesde);
        Controls.Add(lblDesde);
        Controls.Add(cmbClienteFiltro);
        Controls.Add(lblClienteFiltro);
        MinimumSize = new Size(950, 550);
        Name = "FrmPedidos";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Pedidos";
        Shown += FrmPedidos_Shown;

        ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

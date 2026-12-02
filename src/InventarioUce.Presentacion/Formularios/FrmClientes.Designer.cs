#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmClientes
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblBuscar = null!;
    private TextBox txtBusqueda = null!;
    private CheckBox chkSoloActivos = null!;
    private Button btnBuscar = null!;
    private Button btnLimpiar = null!;
    private DataGridView dgvClientes = null!;
    private Label lblNombre = null!;
    private TextBox txtNombre = null!;
    private Label lblDocumento = null!;
    private TextBox txtDocumento = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblTelefono = null!;
    private TextBox txtTelefono = null!;
    private Label lblDireccion = null!;
    private TextBox txtDireccion = null!;
    private CheckBox chkActivo = null!;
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

        lblBuscar = new Label();
        txtBusqueda = new TextBox();
        chkSoloActivos = new CheckBox();
        btnBuscar = new Button();
        btnLimpiar = new Button();
        dgvClientes = new DataGridView();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblDocumento = new Label();
        txtDocumento = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        lblDireccion = new Label();
        txtDireccion = new TextBox();
        chkActivo = new CheckBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        btnCerrar = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
        SuspendLayout();

        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(20, 20);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(42, 15);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar";

        txtBusqueda.Location = new Point(90, 17);
        txtBusqueda.Name = "txtBusqueda";
        txtBusqueda.PlaceholderText = "Nombre o documento";
        txtBusqueda.Size = new Size(260, 23);
        txtBusqueda.TabIndex = 1;

        chkSoloActivos.AutoSize = true;
        chkSoloActivos.Location = new Point(370, 19);
        chkSoloActivos.Name = "chkSoloActivos";
        chkSoloActivos.Size = new Size(95, 19);
        chkSoloActivos.TabIndex = 2;
        chkSoloActivos.Text = "Solo activos";
        chkSoloActivos.UseVisualStyleBackColor = true;

        btnBuscar.Location = new Point(490, 16);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(85, 26);
        btnBuscar.TabIndex = 3;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;

        btnLimpiar.Location = new Point(585, 16);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(85, 26);
        btnLimpiar.TabIndex = 4;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click += btnLimpiar_Click;

        dgvClientes.AllowUserToAddRows = false;
        dgvClientes.AllowUserToDeleteRows = false;
        dgvClientes.AllowUserToResizeRows = false;
        dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvClientes.AutoGenerateColumns = false;
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClientes.Columns.AddRange(new DataGridViewColumn[]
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
                Name = "colDocumento",
                HeaderText = "Documento",
                DataPropertyName = "Document",
                Width = 110,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colEmail",
                HeaderText = "Correo",
                DataPropertyName = "Email",
                Width = 180,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colTelefono",
                HeaderText = "Teléfono",
                DataPropertyName = "Phone",
                Width = 110,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colDireccion",
                HeaderText = "Dirección",
                DataPropertyName = "Address",
                Width = 180,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                Width = 80,
                ReadOnly = true
            },
            new DataGridViewTextBoxColumn
            {
                Name = "colHistorial",
                HeaderText = "Pedidos",
                Width = 70,
                ReadOnly = true
            }
        });
        dgvClientes.Location = new Point(20, 55);
        dgvClientes.MultiSelect = false;
        dgvClientes.Name = "dgvClientes";
        dgvClientes.ReadOnly = true;
        dgvClientes.RowHeadersVisible = false;
        dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvClientes.Size = new Size(960, 260);
        dgvClientes.TabIndex = 5;
        dgvClientes.SelectionChanged += dgvClientes_SelectionChanged;

        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(20, 335);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(54, 15);
        lblNombre.TabIndex = 6;
        lblNombre.Text = "Nombre";

        txtNombre.Location = new Point(90, 332);
        txtNombre.MaxLength = 150;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(250, 23);
        txtNombre.TabIndex = 7;

        lblDocumento.AutoSize = true;
        lblDocumento.Location = new Point(365, 335);
        lblDocumento.Name = "lblDocumento";
        lblDocumento.Size = new Size(70, 15);
        lblDocumento.TabIndex = 8;
        lblDocumento.Text = "Documento";

        txtDocumento.Location = new Point(445, 332);
        txtDocumento.MaxLength = 20;
        txtDocumento.Name = "txtDocumento";
        txtDocumento.Size = new Size(150, 23);
        txtDocumento.TabIndex = 9;

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(620, 335);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(42, 15);
        lblEmail.TabIndex = 10;
        lblEmail.Text = "Correo";

        txtEmail.Location = new Point(680, 332);
        txtEmail.MaxLength = 150;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(300, 23);
        txtEmail.TabIndex = 11;

        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(20, 375);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Size = new Size(52, 15);
        lblTelefono.TabIndex = 12;
        lblTelefono.Text = "Teléfono";

        txtTelefono.Location = new Point(90, 372);
        txtTelefono.MaxLength = 20;
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(150, 23);
        txtTelefono.TabIndex = 13;

        lblDireccion.AutoSize = true;
        lblDireccion.Location = new Point(270, 375);
        lblDireccion.Name = "lblDireccion";
        lblDireccion.Size = new Size(60, 15);
        lblDireccion.TabIndex = 14;
        lblDireccion.Text = "Dirección";

        txtDireccion.Location = new Point(340, 372);
        txtDireccion.MaxLength = 250;
        txtDireccion.Name = "txtDireccion";
        txtDireccion.Size = new Size(400, 23);
        txtDireccion.TabIndex = 15;

        chkActivo.AutoSize = true;
        chkActivo.Location = new Point(780, 376);
        chkActivo.Name = "chkActivo";
        chkActivo.Size = new Size(60, 19);
        chkActivo.TabIndex = 16;
        chkActivo.Text = "Activo";
        chkActivo.UseVisualStyleBackColor = true;

        btnNuevo.Location = new Point(20, 420);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(90, 30);
        btnNuevo.TabIndex = 17;
        btnNuevo.Text = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Location = new Point(120, 420);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(90, 30);
        btnGuardar.TabIndex = 18;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;

        btnEliminar.Location = new Point(220, 420);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(90, 30);
        btnEliminar.TabIndex = 19;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;

        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrar.Location = new Point(890, 420);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(90, 30);
        btnCerrar.TabIndex = 20;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 470);
        Controls.Add(btnCerrar);
        Controls.Add(btnEliminar);
        Controls.Add(btnGuardar);
        Controls.Add(btnNuevo);
        Controls.Add(chkActivo);
        Controls.Add(txtDireccion);
        Controls.Add(lblDireccion);
        Controls.Add(txtTelefono);
        Controls.Add(lblTelefono);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(txtDocumento);
        Controls.Add(lblDocumento);
        Controls.Add(txtNombre);
        Controls.Add(lblNombre);
        Controls.Add(dgvClientes);
        Controls.Add(btnLimpiar);
        Controls.Add(btnBuscar);
        Controls.Add(chkSoloActivos);
        Controls.Add(txtBusqueda);
        Controls.Add(lblBuscar);
        MinimumSize = new Size(880, 500);
        Name = "FrmClientes";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Clientes";
        Shown += FrmClientes_Shown;

        ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

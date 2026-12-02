#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmCategorias
{
    private System.ComponentModel.IContainer? components = null;

    private DataGridView dgvCategorias = null!;
    private Label lblNombre = null!;
    private TextBox txtNombre = null!;
    private Label lblModo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnEliminar = null!;
    private Button btnLimpiar = null!;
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

        dgvCategorias = new DataGridView();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblModo = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnEliminar = new Button();
        btnLimpiar = new Button();
        btnCerrar = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
        SuspendLayout();

        dgvCategorias.AllowUserToAddRows = false;
        dgvCategorias.AllowUserToDeleteRows = false;
        dgvCategorias.AllowUserToResizeRows = false;
        dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategorias.AutoGenerateColumns = false;
        dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategorias.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Id",
                DataPropertyName = "Id",
                Width = 60,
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
                Name = "colProductos",
                HeaderText = "Productos",
                DataPropertyName = "CantidadProductos",
                Width = 110,
                ReadOnly = true
            }
        });
        dgvCategorias.Location = new Point(20, 20);
        dgvCategorias.MultiSelect = false;
        dgvCategorias.Name = "dgvCategorias";
        dgvCategorias.ReadOnly = true;
        dgvCategorias.RowHeadersVisible = false;
        dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategorias.Size = new Size(780, 270);
        dgvCategorias.TabIndex = 0;
        dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;

        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(20, 315);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(54, 15);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombre";

        txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNombre.Location = new Point(90, 312);
        txtNombre.MaxLength = 100;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(320, 23);
        txtNombre.TabIndex = 2;

        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNuevo.Location = new Point(430, 311);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(85, 30);
        btnNuevo.TabIndex = 3;
        btnNuevo.Text = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;

        btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGuardar.Location = new Point(521, 311);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(85, 30);
        btnGuardar.TabIndex = 4;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;

        btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEliminar.Location = new Point(612, 311);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(85, 30);
        btnEliminar.TabIndex = 5;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;

        btnLimpiar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLimpiar.Location = new Point(703, 311);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(85, 30);
        btnLimpiar.TabIndex = 6;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click += btnLimpiar_Click;

        lblModo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblModo.Location = new Point(20, 355);
        lblModo.Name = "lblModo";
        lblModo.Size = new Size(650, 20);
        lblModo.TabIndex = 7;
        lblModo.Text = "Modo administración";

        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrar.Location = new Point(703, 351);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(85, 30);
        btnCerrar.TabIndex = 8;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(820, 405);
        Controls.Add(btnCerrar);
        Controls.Add(lblModo);
        Controls.Add(btnLimpiar);
        Controls.Add(btnEliminar);
        Controls.Add(btnGuardar);
        Controls.Add(btnNuevo);
        Controls.Add(txtNombre);
        Controls.Add(lblNombre);
        Controls.Add(dgvCategorias);
        MinimumSize = new Size(700, 400);
        Name = "FrmCategorias";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Categorías";
        Shown += FrmCategorias_Shown;

        ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

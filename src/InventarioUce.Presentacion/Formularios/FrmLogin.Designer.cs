#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmLogin
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblTitulo = null!;
    private Label lblSubtitulo = null!;
    private Label lblUsuario = null!;
    private TextBox txtUsuario = null!;
    private Label lblContrasena = null!;
    private TextBox txtContrasena = null!;
    private CheckBox chkMostrarContrasena = null!;
    private Label lblMensaje = null!;
    private Button btnIngresar = null!;
    private Button btnSalir = null!;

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

        lblTitulo = new Label();
        lblSubtitulo = new Label();
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblContrasena = new Label();
        txtContrasena = new TextBox();
        chkMostrarContrasena = new CheckBox();
        lblMensaje = new Label();
        btnIngresar = new Button();
        btnSalir = new Button();

        SuspendLayout();

        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitulo.Location = new Point(30, 18);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(190, 37);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Iniciar sesión";

        lblSubtitulo.AutoSize = true;
        lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
        lblSubtitulo.Location = new Point(32, 58);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(300, 17);
        lblSubtitulo.TabIndex = 1;
        lblSubtitulo.Text = "Ingrese sus credenciales para acceder al inventario.";

        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(32, 96);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(50, 15);
        lblUsuario.TabIndex = 2;
        lblUsuario.Text = "Usuario";

        txtUsuario.Location = new Point(130, 92);
        txtUsuario.MaxLength = 50;
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(290, 23);
        txtUsuario.TabIndex = 3;

        lblContrasena.AutoSize = true;
        lblContrasena.Location = new Point(32, 136);
        lblContrasena.Name = "lblContrasena";
        lblContrasena.Size = new Size(65, 15);
        lblContrasena.TabIndex = 4;
        lblContrasena.Text = "Contraseña";

        txtContrasena.Location = new Point(130, 132);
        txtContrasena.Name = "txtContrasena";
        txtContrasena.Size = new Size(290, 23);
        txtContrasena.TabIndex = 5;
        txtContrasena.UseSystemPasswordChar = true;

        chkMostrarContrasena.AutoSize = true;
        chkMostrarContrasena.Location = new Point(130, 165);
        chkMostrarContrasena.Name = "chkMostrarContrasena";
        chkMostrarContrasena.Size = new Size(130, 19);
        chkMostrarContrasena.TabIndex = 6;
        chkMostrarContrasena.Text = "Mostrar contraseña";
        chkMostrarContrasena.UseVisualStyleBackColor = true;
        chkMostrarContrasena.CheckedChanged += chkMostrarContrasena_CheckedChanged;

        lblMensaje.AutoSize = false;
        lblMensaje.ForeColor = Color.Firebrick;
        lblMensaje.Location = new Point(32, 194);
        lblMensaje.Name = "lblMensaje";
        lblMensaje.Size = new Size(388, 40);
        lblMensaje.TabIndex = 7;
        lblMensaje.Text = string.Empty;

        btnIngresar.Location = new Point(230, 248);
        btnIngresar.Name = "btnIngresar";
        btnIngresar.Size = new Size(90, 32);
        btnIngresar.TabIndex = 8;
        btnIngresar.Text = "Ingresar";
        btnIngresar.UseVisualStyleBackColor = true;
        btnIngresar.Click += btnIngresar_Click;

        btnSalir.DialogResult = DialogResult.Cancel;
        btnSalir.Location = new Point(330, 248);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(90, 32);
        btnSalir.TabIndex = 9;
        btnSalir.Text = "Salir";
        btnSalir.UseVisualStyleBackColor = true;

        AcceptButton = btnIngresar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnSalir;
        ClientSize = new Size(460, 300);
        Controls.Add(btnSalir);
        Controls.Add(btnIngresar);
        Controls.Add(lblMensaje);
        Controls.Add(chkMostrarContrasena);
        Controls.Add(txtContrasena);
        Controls.Add(lblContrasena);
        Controls.Add(txtUsuario);
        Controls.Add(lblUsuario);
        Controls.Add(lblSubtitulo);
        Controls.Add(lblTitulo);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Iniciar sesión - Inventario UCE";
        Shown += FrmLogin_Shown;

        ResumeLayout(false);
        PerformLayout();
    }
}

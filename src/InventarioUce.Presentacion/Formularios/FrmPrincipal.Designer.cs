#nullable enable

namespace InventarioUce.Presentacion.Formularios;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip menuPrincipal = null!;
    private ToolStripMenuItem menuCatalogo = null!;
    private ToolStripMenuItem menuCategorias = null!;
    private ToolStripMenuItem menuProductos = null!;
    private ToolStripMenuItem menuVentas = null!;
    private ToolStripMenuItem menuClientes = null!;
    private ToolStripMenuItem menuPedidos = null!;
    private ToolStripMenuItem menuArchivo = null!;
    private ToolStripMenuItem menuCerrarSesion = null!;
    private ToolStripSeparator menuSeparadorArchivo = null!;
    private ToolStripMenuItem menuSalir = null!;
    private ToolStripMenuItem menuAyuda = null!;
    private ToolStripMenuItem menuEstadoBaseDatos = null!;
    private ToolStripSeparator menuSeparadorAyuda = null!;
    private ToolStripMenuItem menuAcercaDe = null!;
    private Panel panelNavegacion = null!;
    private Panel panelContenido = null!;
    private StatusStrip estadoPrincipal = null!;
    private ToolStripStatusLabel lblAplicacion = null!;
    private ToolStripStatusLabel lblVersion = null!;
    private ToolStripStatusLabel lblEntorno = null!;
    private ToolStripStatusLabel lblUsuario = null!;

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

        menuPrincipal = new MenuStrip();
        menuCatalogo = new ToolStripMenuItem();
        menuCategorias = new ToolStripMenuItem();
        menuProductos = new ToolStripMenuItem();
        menuVentas = new ToolStripMenuItem();
        menuClientes = new ToolStripMenuItem();
        menuPedidos = new ToolStripMenuItem();
        menuArchivo = new ToolStripMenuItem();
        menuCerrarSesion = new ToolStripMenuItem();
        menuSeparadorArchivo = new ToolStripSeparator();
        menuSalir = new ToolStripMenuItem();
        menuAyuda = new ToolStripMenuItem();
        menuEstadoBaseDatos = new ToolStripMenuItem();
        menuSeparadorAyuda = new ToolStripSeparator();
        menuAcercaDe = new ToolStripMenuItem();
        panelNavegacion = new Panel();
        panelContenido = new Panel();
        estadoPrincipal = new StatusStrip();
        lblAplicacion = new ToolStripStatusLabel();
        lblVersion = new ToolStripStatusLabel();
        lblEntorno = new ToolStripStatusLabel();
        lblUsuario = new ToolStripStatusLabel();

        menuPrincipal.SuspendLayout();
        estadoPrincipal.SuspendLayout();
        SuspendLayout();

        menuPrincipal.Items.AddRange(new ToolStripItem[]
        {
            menuCatalogo,
            menuVentas,
            menuArchivo,
            menuAyuda
        });
        menuPrincipal.Location = new Point(0, 0);
        menuPrincipal.Name = "menuPrincipal";
        menuPrincipal.Padding = new Padding(8, 2, 0, 2);
        menuPrincipal.Size = new Size(1200, 28);
        menuPrincipal.TabIndex = 0;

        menuCatalogo.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuCategorias,
            menuProductos
        });
        menuCatalogo.Name = "menuCatalogo";
        menuCatalogo.Size = new Size(67, 24);
        menuCatalogo.Text = "Catálogo";

        menuCategorias.Name = "menuCategorias";
        menuCategorias.Size = new Size(150, 22);
        menuCategorias.Text = "Categorías";
        menuCategorias.Click += menuCategorias_Click;

        menuProductos.Name = "menuProductos";
        menuProductos.Size = new Size(150, 22);
        menuProductos.Text = "Productos";
        menuProductos.Click += menuProductos_Click;

        menuVentas.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuClientes,
            menuPedidos
        });
        menuVentas.Name = "menuVentas";
        menuVentas.Size = new Size(55, 24);
        menuVentas.Text = "Ventas";

        menuClientes.Name = "menuClientes";
        menuClientes.Size = new Size(150, 22);
        menuClientes.Text = "Clientes";
        menuClientes.Click += menuClientes_Click;

        menuPedidos.Name = "menuPedidos";
        menuPedidos.Size = new Size(150, 22);
        menuPedidos.Text = "Pedidos";
        menuPedidos.Click += menuPedidos_Click;

        menuArchivo.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuCerrarSesion,
            menuSeparadorArchivo,
            menuSalir
        });
        menuArchivo.Name = "menuArchivo";
        menuArchivo.Size = new Size(60, 24);
        menuArchivo.Text = "&Archivo";

        menuCerrarSesion.Name = "menuCerrarSesion";
        menuCerrarSesion.Size = new Size(150, 22);
        menuCerrarSesion.Text = "Cerrar sesión";
        menuCerrarSesion.Click += menuCerrarSesion_Click;

        menuSeparadorArchivo.Name = "menuSeparadorArchivo";
        menuSeparadorArchivo.Size = new Size(147, 6);

        menuSalir.Name = "menuSalir";
        menuSalir.ShortcutKeys = Keys.Alt | Keys.F4;
        menuSalir.Size = new Size(150, 22);
        menuSalir.Text = "Salir";
        menuSalir.Click += menuSalir_Click;

        menuAyuda.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuEstadoBaseDatos,
            menuSeparadorAyuda,
            menuAcercaDe
        });
        menuAyuda.Name = "menuAyuda";
        menuAyuda.Size = new Size(53, 24);
        menuAyuda.Text = "A&yuda";

        menuEstadoBaseDatos.Name = "menuEstadoBaseDatos";
        menuEstadoBaseDatos.Size = new Size(200, 22);
        menuEstadoBaseDatos.Text = "Estado de la base de datos";
        menuEstadoBaseDatos.Click += menuEstadoBaseDatos_Click;

        menuSeparadorAyuda.Name = "menuSeparadorAyuda";
        menuSeparadorAyuda.Size = new Size(197, 6);

        menuAcercaDe.Name = "menuAcercaDe";
        menuAcercaDe.Size = new Size(150, 22);
        menuAcercaDe.Text = "Acerca de";
        menuAcercaDe.Click += menuAcercaDe_Click;

        panelNavegacion.Dock = DockStyle.Left;
        panelNavegacion.Location = new Point(0, 28);
        panelNavegacion.Name = "panelNavegacion";
        panelNavegacion.Size = new Size(230, 708);
        panelNavegacion.TabIndex = 1;

        panelContenido.Dock = DockStyle.Fill;
        panelContenido.Location = new Point(230, 28);
        panelContenido.Name = "panelContenido";
        panelContenido.Padding = new Padding(24);
        panelContenido.Size = new Size(970, 708);
        panelContenido.TabIndex = 2;

        estadoPrincipal.Items.AddRange(new ToolStripItem[]
        {
            lblAplicacion,
            lblVersion,
            lblEntorno,
            lblUsuario
        });
        estadoPrincipal.Location = new Point(0, 736);
        estadoPrincipal.Name = "estadoPrincipal";
        estadoPrincipal.Size = new Size(1200, 24);
        estadoPrincipal.TabIndex = 3;

        lblAplicacion.Name = "lblAplicacion";
        lblAplicacion.Size = new Size(100, 19);
        lblAplicacion.Text = "Inventario UCE";

        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(100, 19);
        lblVersion.Text = "Versión";

        lblEntorno.Name = "lblEntorno";
        lblEntorno.Size = new Size(100, 19);
        lblEntorno.Text = "Entorno";

        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(100, 19);
        lblUsuario.Spring = true;
        lblUsuario.Text = "Usuario: sin sesión";
        lblUsuario.TextAlign = ContentAlignment.MiddleRight;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 760);
        Controls.Add(panelContenido);
        Controls.Add(panelNavegacion);
        Controls.Add(estadoPrincipal);
        Controls.Add(menuPrincipal);
        MainMenuStrip = menuPrincipal;
        MinimumSize = new Size(1000, 650);
        Name = "FrmPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Inventario UCE";
        FormClosing += FrmPrincipal_FormClosing;

        menuPrincipal.ResumeLayout(false);
        menuPrincipal.PerformLayout();
        estadoPrincipal.ResumeLayout(false);
        estadoPrincipal.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}

using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Conexion;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

/// <summary>
/// Ventana principal con navegación lateral y panel de indicadores.
/// </summary>
public partial class FrmPrincipal : Form
{
    private readonly OpcionesAplicacion _opciones;
    private readonly IComprobadorConexion _comprobadorConexion;
    private readonly ISesionActual _sesionActual;
    private readonly IServicioAutenticacion _servicioAutenticacion;
    private readonly IServicioResumen _servicioResumen;
    private readonly IServiceProvider _proveedorServicios;

    private Label? _lblBienvenida;
    private Label? _lblSubtitulo;
    private Label? _lblRolInfo;
    private Label? _lblActualizado;
    private Label? _lblNavUsuario;
    private Label? _lblTotalProductos;
    private Label? _lblStockBajo;
    private Label? _lblPedidos;
    private Label? _lblVentas;

    private bool _salidaConfirmada;

    public FrmPrincipal(
        IOptions<OpcionesAplicacion> opciones,
        IComprobadorConexion comprobadorConexion,
        ISesionActual sesionActual,
        IServicioAutenticacion servicioAutenticacion,
        IServicioResumen servicioResumen,
        IServiceProvider proveedorServicios)
    {
        _opciones = opciones.Value;
        _comprobadorConexion = comprobadorConexion;
        _sesionActual = sesionActual;
        _servicioAutenticacion = servicioAutenticacion;
        _servicioResumen = servicioResumen;
        _proveedorServicios = proveedorServicios;

        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
        ConstruirNavegacionLateral();
        ConstruirPanelResumen();
        AplicarOpciones();
        AplicarSesion();
    }

    /// <summary>
    /// Indica a Program que debe volver al formulario de acceso.
    /// </summary>
    public bool CierreSesionSolicitado { get; private set; }

    private void AplicarOpciones()
    {
        Text = $"{_opciones.Nombre} {_opciones.Version}";
        lblAplicacion.Text = _opciones.Nombre;
        lblVersion.Text = $"Versión {_opciones.Version}";
        lblEntorno.Text = $"Entorno: {_opciones.Entorno}";
    }

    private void AplicarSesion()
    {
        var usuario = _sesionActual.Usuario;

        lblUsuario.Text = usuario is null
            ? "Usuario: sin sesión"
            : $"Usuario: {usuario.FullName} ({usuario.Role})";

        if (_lblBienvenida is not null)
        {
            _lblBienvenida.Text = usuario is null
                ? "Bienvenido"
                : $"Hola, {usuario.FullName}";
        }

        if (_lblSubtitulo is not null)
        {
            _lblSubtitulo.Text = "Resumen general del inventario";
        }

        if (_lblRolInfo is not null)
        {
            _lblRolInfo.Text = usuario is null
                ? "Sin sesión activa"
                : $"Rol: {usuario.Role}";
        }

        if (_lblNavUsuario is not null)
        {
            _lblNavUsuario.Text = usuario is null
                ? "Sin sesión"
                : $"{usuario.FullName}{Environment.NewLine}{usuario.Role}";
        }
    }

    private void ConstruirNavegacionLateral()
    {
        panelNavegacion.BackColor = TemaVisual.ColorTarjeta;
        panelNavegacion.Controls.Clear();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = TemaVisual.ColorTarjeta
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));

        var logo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(16, 20, 28),
            Padding = new Padding(12, 10, 12, 8)
        };
        logo.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        logo.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

        var lblLogo = new Label
        {
            Text = "INVENTARIO",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };

        var lblLogoSub = new Label
        {
            Text = "UCE",
            Dock = DockStyle.Fill,
            Font = TemaVisual.FuentePequena,
            ForeColor = TemaVisual.ColorTextoSecundario,
            TextAlign = ContentAlignment.TopCenter,
            BackColor = Color.Transparent
        };

        logo.Controls.Add(lblLogo, 0, 0);
        logo.Controls.Add(lblLogoSub, 0, 1);

        var botones = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = TemaVisual.ColorTarjeta,
            Padding = new Padding(0, 12, 0, 0)
        };

        botones.Controls.Add(CrearBotonNavegacion("Resumen", (_, _) =>
        {
            _ = CargarResumenAsync();
        }));
        botones.Controls.Add(CrearBotonNavegacion("Categorías", (_, _) => AbrirFormulario<FrmCategorias>()));
        botones.Controls.Add(CrearBotonNavegacion("Productos", (_, _) => AbrirFormulario<FrmProductos>()));
        botones.Controls.Add(CrearBotonNavegacion("Clientes", (_, _) => AbrirFormulario<FrmClientes>()));
        botones.Controls.Add(CrearBotonNavegacion("Pedidos", (_, _) => AbrirFormulario<FrmPedidos>()));

        var pie = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = TemaVisual.ColorTarjeta,
            Padding = new Padding(12, 8, 12, 8)
        };

        _lblNavUsuario = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = TemaVisual.ColorTextoSecundario,
            Font = TemaVisual.FuentePequena,
            BackColor = Color.Transparent
        };
        pie.Controls.Add(_lblNavUsuario);

        layout.Controls.Add(logo, 0, 0);
        layout.Controls.Add(botones, 0, 1);
        layout.Controls.Add(pie, 0, 2);

        panelNavegacion.Controls.Add(layout);
    }

    private Button CrearBotonNavegacion(string texto, EventHandler alHacerClic)
    {
        var boton = new Button
        {
            Text = "   " + texto,
            Width = 230,
            Height = 44,
            Margin = new Padding(0),
            FlatStyle = FlatStyle.Flat,
            BackColor = TemaVisual.ColorTarjeta,
            ForeColor = TemaVisual.ColorTextoSecundario,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = TemaVisual.FuenteNormal,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        boton.FlatAppearance.BorderSize = 0;
        boton.FlatAppearance.MouseOverBackColor = TemaVisual.ColorTarjetaSecundaria;
        boton.FlatAppearance.MouseDownBackColor = TemaVisual.ColorBotonPrimario;
        boton.Click += alHacerClic;
        TemaVisual.AplicarBordesRedondeados(boton);

        return boton;
    }

    private void ConstruirPanelResumen()
    {
        panelContenido.BackColor = TemaVisual.ColorFondo;
        panelContenido.Controls.Clear();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = TemaVisual.ColorFondo
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 98F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layout.Controls.Add(CrearEncabezadoResumen(), 0, 0);
        layout.Controls.Add(CrearTarjetasResumen(), 0, 1);
        layout.Controls.Add(CrearAccesosRapidos(), 0, 2);

        panelContenido.Controls.Add(layout);
    }

    private Control CrearEncabezadoResumen()
    {
        var contenedor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = TemaVisual.ColorFondo
        };
        contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));

        var textos = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = TemaVisual.ColorFondo
        };

        _lblBienvenida = new Label
        {
            AutoSize = true,
            Font = TemaVisual.FuenteTituloGrande,
            ForeColor = TemaVisual.ColorTexto,
            BackColor = Color.Transparent,
            Text = "Bienvenido"
        };

        _lblSubtitulo = new Label
        {
            AutoSize = true,
            Font = TemaVisual.FuenteSubtitulo,
            ForeColor = TemaVisual.ColorTextoSecundario,
            BackColor = Color.Transparent,
            Text = "Resumen general del inventario"
        };

        _lblRolInfo = new Label
        {
            AutoSize = true,
            Font = TemaVisual.FuentePequena,
            ForeColor = TemaVisual.ColorTextoSecundario,
            BackColor = Color.Transparent
        };

        textos.Controls.Add(_lblBienvenida);
        textos.Controls.Add(_lblSubtitulo);
        textos.Controls.Add(_lblRolInfo);

        var acciones = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = TemaVisual.ColorFondo
        };

        var btnActualizar = TemaVisual.CrearBoton("Actualizar resumen", false, 170, 36);
        btnActualizar.Margin = new Padding(0, 8, 0, 6);
        btnActualizar.Click += async (_, _) => await CargarResumenAsync();

        _lblActualizado = new Label
        {
            AutoSize = true,
            Font = TemaVisual.FuentePequena,
            ForeColor = TemaVisual.ColorTextoSecundario,
            BackColor = Color.Transparent
        };

        acciones.Controls.Add(btnActualizar);
        acciones.Controls.Add(_lblActualizado);

        contenedor.Controls.Add(textos, 0, 0);
        contenedor.Controls.Add(acciones, 1, 0);

        return contenedor;
    }

    private Control CrearTarjetasResumen()
    {
        var tarjetas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = TemaVisual.ColorFondo
        };

        for (var i = 0; i < 4; i++)
        {
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        var tarjetaProductos = TemaVisual.CrearTarjeta("Productos registrados", out _lblTotalProductos, out var detalleProductos);
        detalleProductos.Text = "En el catálogo";

        var tarjetaStock = TemaVisual.CrearTarjeta("Existencia baja", out _lblStockBajo, out var detalleStock);
        detalleStock.Text = "Requieren reposición";
        _lblStockBajo.ForeColor = TemaVisual.ColorAdvertencia;

        var tarjetaPedidos = TemaVisual.CrearTarjeta("Pedidos registrados", out _lblPedidos, out var detallePedidos);
        detallePedidos.Text = "Historial completo";

        var tarjetaVentas = TemaVisual.CrearTarjeta("Ventas del día", out _lblVentas, out var detalleVentas);
        detalleVentas.Text = "Total facturado hoy";

        tarjetas.Controls.Add(tarjetaProductos, 0, 0);
        tarjetas.Controls.Add(tarjetaStock, 1, 0);
        tarjetas.Controls.Add(tarjetaPedidos, 2, 0);
        tarjetas.Controls.Add(tarjetaVentas, 3, 0);

        return tarjetas;
    }

    private Control CrearAccesosRapidos()
    {
        var contenedor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = TemaVisual.ColorFondo
        };
        contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var titulo = new Label
        {
            Text = "Accesos rápidos",
            Dock = DockStyle.Fill,
            Font = TemaVisual.FuenteTitulo,
            ForeColor = TemaVisual.ColorTexto,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var centrador = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = TemaVisual.ColorFondo
        };
        centrador.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centrador.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        centrador.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centrador.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        centrador.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        centrador.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var acciones = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = TemaVisual.ColorFondo,
            Anchor = AnchorStyles.None
        };

        var btnCategorias = CrearBotonAccesoRapido("Categorías", () => AbrirFormulario<FrmCategorias>());
        var btnProductos = CrearBotonAccesoRapido("Productos", () => AbrirFormulario<FrmProductos>());
        var btnClientes = CrearBotonAccesoRapido("Clientes", () => AbrirFormulario<FrmClientes>());
        var btnPedidos = CrearBotonAccesoRapido("Pedidos", () => AbrirFormulario<FrmPedidos>());

        acciones.Controls.Add(btnCategorias, 0, 0);
        acciones.Controls.Add(btnProductos, 1, 0);
        acciones.Controls.Add(btnClientes, 0, 1);
        acciones.Controls.Add(btnPedidos, 1, 1);

        centrador.Controls.Add(acciones, 1, 1);
        contenedor.Controls.Add(titulo, 0, 0);
        contenedor.Controls.Add(centrador, 0, 1);

        return contenedor;
    }

    private Button CrearBotonAccesoRapido(string texto, Action accion)
    {
        var boton = TemaVisual.CrearBoton(texto, false, 200, 46);
        boton.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        boton.Margin = new Padding(3);
        boton.Dock = DockStyle.Fill;
        boton.Click += (_, _) => accion();
        return boton;
    }

    private async Task CargarResumenAsync()
    {
        try
        {
            var resumen = await _servicioResumen.ObtenerResumenAsync();
            MostrarResumen(resumen);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "No se pudo cargar el resumen del panel principal");
            MostrarError("No se pudo cargar el resumen del inventario.");
        }
    }

    private void MostrarResumen(ResumenPanelDto resumen)
    {
        if (_lblTotalProductos is null ||
            _lblStockBajo is null ||
            _lblPedidos is null ||
            _lblVentas is null)
        {
            return;
        }

        _lblTotalProductos.Text = resumen.TotalProductos.ToString();
        _lblStockBajo.Text = resumen.ProductosStockBajo.ToString();
        _lblStockBajo.ForeColor = resumen.ProductosStockBajo > 0
            ? TemaVisual.ColorAdvertencia
            : TemaVisual.ColorTexto;
        _lblPedidos.Text = resumen.TotalPedidos.ToString();
        _lblVentas.Text = resumen.VentasDelDia.ToString("N2");

        if (_lblActualizado is not null)
        {
            _lblActualizado.Text = $"Actualizado {DateTime.Now:HH:mm}";
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Log.Information(
            "Ventana principal iniciada para {Usuario} con rol {Rol}",
            _sesionActual.Usuario?.Username ?? "(sin sesión)",
            _sesionActual.Usuario?.Role ?? "(sin rol)");

        _ = CargarResumenAsync();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Log.Information("Ventana principal cerrada");
        base.OnFormClosed(e);
    }

    private void menuCategorias_Click(object? sender, EventArgs e)
    {
        AbrirFormulario<FrmCategorias>();
    }

    private void menuProductos_Click(object? sender, EventArgs e)
    {
        AbrirFormulario<FrmProductos>();
    }

    private void menuClientes_Click(object? sender, EventArgs e)
    {
        AbrirFormulario<FrmClientes>();
    }

    private void menuPedidos_Click(object? sender, EventArgs e)
    {
        AbrirFormulario<FrmPedidos>();
    }

    private void AbrirFormulario<TFormulario>() where TFormulario : Form
    {
        try
        {
            using var formulario = _proveedorServicios.GetRequiredService<TFormulario>();
            formulario.ShowDialog(this);
            _ = CargarResumenAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al abrir el formulario {Formulario}", typeof(TFormulario).Name);
            MostrarError("No se pudo abrir el formulario solicitado.");
        }
    }

    private void menuCerrarSesion_Click(object? sender, EventArgs e)
    {
        var respuesta = MessageBox.Show(
            "¿Desea cerrar la sesión actual?",
            "Cerrar sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        _servicioAutenticacion.CerrarSesion();
        CierreSesionSolicitado = true;
        _salidaConfirmada = true;
        Close();
    }

    private void menuSalir_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void menuEstadoBaseDatos_Click(object? sender, EventArgs e)
    {
        var resultado = _comprobadorConexion.Verificar();

        if (resultado.Exito)
        {
            Log.Information("Comprobación manual de la base de datos: {Mensaje}", resultado.Mensaje);
            MessageBox.Show(
                resultado.Mensaje,
                "Estado de la base de datos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        Log.Warning("Comprobación manual fallida de la base de datos: {Mensaje}", resultado.Mensaje);
        MessageBox.Show(
            $"{resultado.Mensaje}{Environment.NewLine}{Environment.NewLine}" +
            "Ejecute el script database/crear_base.sql y vuelva a intentarlo.",
            "Estado de la base de datos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private void menuAcercaDe_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            $"{_opciones.Nombre}{Environment.NewLine}" +
            $"Versión {_opciones.Version}{Environment.NewLine}" +
            $"Entorno: {_opciones.Entorno}{Environment.NewLine}{Environment.NewLine}" +
            "Sistema de gestión de inventario.",
            "Acerca de",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_salidaConfirmada || e.CloseReason != CloseReason.UserClosing)
        {
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea salir de la aplicación?",
            "Confirmar salida",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta == DialogResult.Yes)
        {
            _salidaConfirmada = true;
            return;
        }

        e.Cancel = true;
    }

    private static void MostrarError(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Inventario UCE",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}

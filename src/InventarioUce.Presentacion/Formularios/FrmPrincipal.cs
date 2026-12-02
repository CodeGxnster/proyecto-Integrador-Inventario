using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Conexion;
using InventarioUce.Comun.Seguridad;
using InventarioUce.LogicaNegocio.Servicios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

/// <summary>
/// Ventana principal de la aplicación. En esta etapa solo presenta la estructura
/// general; los módulos se agregarán en las etapas siguientes.
/// </summary>
public partial class FrmPrincipal : Form
{
    private readonly OpcionesAplicacion _opciones;
    private readonly IComprobadorConexion _comprobadorConexion;
    private readonly ISesionActual _sesionActual;
    private readonly IServicioAutenticacion _servicioAutenticacion;
    private readonly IServiceProvider _proveedorServicios;
    private bool _salidaConfirmada;

    public FrmPrincipal(
        IOptions<OpcionesAplicacion> opciones,
        IComprobadorConexion comprobadorConexion,
        ISesionActual sesionActual,
        IServicioAutenticacion servicioAutenticacion,
        IServiceProvider proveedorServicios)
    {
        _opciones = opciones.Value;
        _comprobadorConexion = comprobadorConexion;
        _sesionActual = sesionActual;
        _servicioAutenticacion = servicioAutenticacion;
        _proveedorServicios = proveedorServicios;
        InitializeComponent();
        AplicarOpciones();
        AplicarSesion();
    }

    /// <summary>
    /// Indica a Program que debe volver al formulario de acceso en lugar de
    /// terminar la aplicación.
    /// </summary>
    public bool CierreSesionSolicitado { get; private set; }

    private void AplicarOpciones()
    {
        Text = $"{_opciones.Nombre} {_opciones.Version}";
        lblTitulo.Text = "Sistema de gestión de inventario";
        lblSubtitulo.Text = "Los módulos de trabajo se habilitarán en las siguientes etapas.";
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
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Log.Information(
            "Ventana principal iniciada para {Usuario} con rol {Rol}",
            _sesionActual.Usuario?.Username ?? "(sin sesión)",
            _sesionActual.Usuario?.Role ?? "(sin rol)");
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
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al abrir el formulario {Formulario}", typeof(TFormulario).Name);
            MessageBox.Show(
                "No se pudo abrir el formulario solicitado.",
                "Inventario UCE",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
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
}

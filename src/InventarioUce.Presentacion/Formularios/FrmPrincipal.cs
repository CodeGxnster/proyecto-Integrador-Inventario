using InventarioUce.Comun.Configuracion;
using InventarioUce.Comun.Conexion;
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
    private bool _salidaConfirmada;

    public FrmPrincipal(
        IOptions<OpcionesAplicacion> opciones,
        IComprobadorConexion comprobadorConexion)
    {
        _opciones = opciones.Value;
        _comprobadorConexion = comprobadorConexion;
        InitializeComponent();
        AplicarOpciones();
    }

    private void AplicarOpciones()
    {
        Text = $"{_opciones.Nombre} {_opciones.Version}";
        lblTitulo.Text = "Sistema de gestión de inventario";
        lblSubtitulo.Text = "Los módulos de trabajo se habilitarán en las siguientes etapas.";
        lblAplicacion.Text = _opciones.Nombre;
        lblVersion.Text = $"Versión {_opciones.Version}";
        lblEntorno.Text = $"Entorno: {_opciones.Entorno}";
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Log.Information("Ventana principal iniciada");
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Log.Information("Ventana principal cerrada");
        base.OnFormClosed(e);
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

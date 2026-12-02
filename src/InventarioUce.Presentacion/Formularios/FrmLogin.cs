using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

/// <summary>
/// Ventana de acceso. Solo devuelve DialogResult.OK cuando las credenciales
/// son válidas y la sesión quedó iniciada.
/// </summary>
public partial class FrmLogin : Form
{
    private readonly IServicioAutenticacion _servicioAutenticacion;

    public FrmLogin(IServicioAutenticacion servicioAutenticacion)
    {
        _servicioAutenticacion = servicioAutenticacion;
        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
        lblMensaje.ForeColor = TemaVisual.ColorPeligro;
    }

    private async void btnIngresar_Click(object? sender, EventArgs e)
    {
        lblMensaje.Text = string.Empty;

        var solicitud = new SolicitudLoginDto
        {
            Username = txtUsuario.Text.Trim(),
            Password = txtContrasena.Text
        };

        try
        {
            btnIngresar.Enabled = false;

            var resultado = await _servicioAutenticacion.IniciarSesionAsync(solicitud);

            if (!resultado.Exito)
            {
                lblMensaje.Text = resultado.Errores.Count > 0
                    ? string.Join(Environment.NewLine, resultado.Errores)
                    : resultado.Mensaje;

                txtContrasena.Clear();
                txtContrasena.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error inesperado durante el inicio de sesión");
            lblMensaje.Text = "No fue posible iniciar sesión. Intente nuevamente.";
        }
        finally
        {
            btnIngresar.Enabled = true;
        }
    }

    private void chkMostrarContrasena_CheckedChanged(object? sender, EventArgs e)
    {
        txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
    }

    private void FrmLogin_Shown(object? sender, EventArgs e)
    {
        txtUsuario.Focus();
    }
}

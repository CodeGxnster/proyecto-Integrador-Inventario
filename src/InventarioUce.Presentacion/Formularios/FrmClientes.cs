using InventarioUce.Comun.Resultados;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

public partial class FrmClientes : Form
{
    private readonly IServicioClientes _servicioClientes;
    private int _clienteId;
    private bool _cargando;
    private bool _limpiando;

    public FrmClientes(IServicioClientes servicioClientes)
    {
        _servicioClientes = servicioClientes;
        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
    }

    private async void FrmClientes_Shown(object? sender, EventArgs e)
    {
        await CargarClientesAsync();
    }

    private async Task CargarClientesAsync()
    {
        try
        {
            _cargando = true;
            var clientes = await _servicioClientes.ListarAsync(
                txtBusqueda.Text,
                chkSoloActivos.Checked);

            dgvClientes.DataSource = clientes.ToList();
            FormatearGrilla();
            LimpiarEditor();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al cargar los clientes");
            MostrarError("No se pudieron cargar los clientes.");
        }
        finally
        {
            _cargando = false;
        }
    }

    private void FormatearGrilla()
    {
        foreach (DataGridViewRow fila in dgvClientes.Rows)
        {
            if (fila.DataBoundItem is not ClienteDto cliente)
            {
                continue;
            }

            fila.Cells["colEstado"].Value = cliente.IsActive ? "Activo" : "Inactivo";
            fila.Cells["colHistorial"].Value = cliente.TienePedidos ? "Sí" : "No";

            if (!cliente.IsActive)
            {
                fila.DefaultCellStyle.BackColor = TemaVisual.ColorFilaInactiva;
                fila.DefaultCellStyle.ForeColor = TemaVisual.ColorTextoSecundario;
            }
            else
            {
                fila.DefaultCellStyle.BackColor = TemaVisual.ColorTarjeta;
                fila.DefaultCellStyle.ForeColor = TemaVisual.ColorTexto;
            }
        }
    }

    private void dgvClientes_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || _limpiando)
        {
            return;
        }

        if (dgvClientes.CurrentRow?.DataBoundItem is not ClienteDto cliente)
        {
            return;
        }

        _clienteId = cliente.Id;
        txtNombre.Text = cliente.Name;
        txtDocumento.Text = cliente.Document;
        txtEmail.Text = cliente.Email ?? string.Empty;
        txtTelefono.Text = cliente.Phone ?? string.Empty;
        txtDireccion.Text = cliente.Address ?? string.Empty;
        chkActivo.Checked = cliente.IsActive;
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        LimpiarEditor();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var dto = new GuardarClienteDto
            {
                Id = _clienteId,
                Name = txtNombre.Text,
                Document = txtDocumento.Text,
                Email = txtEmail.Text,
                Phone = txtTelefono.Text,
                Address = txtDireccion.Text,
                IsActive = chkActivo.Checked
            };

            var resultado = _clienteId == 0
                ? await _servicioClientes.CrearAsync(dto)
                : await _servicioClientes.ActualizarAsync(dto);

            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarClientesAsync();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al guardar un cliente");
            MostrarError("No se pudo guardar el cliente.");
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (_clienteId == 0)
        {
            MostrarInformacion("Seleccione un cliente de la lista.");
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea eliminar el cliente seleccionado? Si tiene pedidos, se desactivará para conservar su historial.",
            "Eliminar cliente",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resultado = await _servicioClientes.EliminarAsync(_clienteId);
            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarClientesAsync();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al eliminar un cliente");
            MostrarError("No se pudo eliminar el cliente.");
        }
    }

    private async void btnBuscar_Click(object? sender, EventArgs e)
    {
        await CargarClientesAsync();
    }

    private async void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBusqueda.Clear();
        chkSoloActivos.Checked = false;
        await CargarClientesAsync();
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void LimpiarEditor()
    {
        _limpiando = true;
        _clienteId = 0;
        dgvClientes.CurrentCell = null;
        dgvClientes.ClearSelection();
        txtNombre.Clear();
        txtDocumento.Clear();
        txtEmail.Clear();
        txtTelefono.Clear();
        txtDireccion.Clear();
        chkActivo.Checked = true;
        _limpiando = false;
        txtNombre.Focus();
    }

    private static void MostrarResultado(ResultadoOperacion<ClienteDto> resultado)
    {
        var mensaje = resultado.Exito
            ? resultado.Mensaje
            : string.Join(Environment.NewLine, resultado.Errores);

        MessageBox.Show(
            mensaje,
            resultado.Exito ? "Clientes" : "No se pudo completar la operación",
            MessageBoxButtons.OK,
            resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private static void MostrarResultado(ResultadoOperacion resultado)
    {
        var mensaje = resultado.Exito
            ? resultado.Mensaje
            : string.Join(Environment.NewLine, resultado.Errores);

        MessageBox.Show(
            mensaje,
            resultado.Exito ? "Clientes" : "No se pudo completar la operación",
            MessageBoxButtons.OK,
            resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private static void MostrarError(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Clientes",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void MostrarInformacion(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Clientes",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

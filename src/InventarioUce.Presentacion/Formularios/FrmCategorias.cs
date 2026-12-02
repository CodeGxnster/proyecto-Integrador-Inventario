using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

public partial class FrmCategorias : Form
{
    private readonly IServicioCategorias _servicioCategorias;
    private readonly ISesionActual _sesionActual;
    private int _categoriaId;
    private bool _cargando;
    private bool _limpiando;

    public FrmCategorias(
        IServicioCategorias servicioCategorias,
        ISesionActual sesionActual)
    {
        _servicioCategorias = servicioCategorias;
        _sesionActual = sesionActual;
        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
    }

    private async void FrmCategorias_Shown(object? sender, EventArgs e)
    {
        ConfigurarPermisos();
        await CargarCategoriasAsync();
    }

    private async Task CargarCategoriasAsync()
    {
        try
        {
            _cargando = true;
            var categorias = await _servicioCategorias.ListarAsync();
            dgvCategorias.DataSource = categorias.ToList();
            LimpiarEditor();
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al cargar las categorías");
            MostrarError("No se pudieron cargar las categorías.");
        }
        finally
        {
            _cargando = false;
        }
    }

    private void ConfigurarPermisos()
    {
        var esAdministrador = _sesionActual.EsAdministrador;

        btnNuevo.Enabled = esAdministrador;
        btnGuardar.Enabled = esAdministrador;
        btnEliminar.Enabled = esAdministrador;
        txtNombre.ReadOnly = !esAdministrador;

        lblModo.Text = esAdministrador
            ? "Modo administración: puede crear y modificar categorías."
            : "Modo consulta: su rol no permite modificar el catálogo.";
    }

    private void dgvCategorias_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || _limpiando)
        {
            return;
        }

        if (dgvCategorias.CurrentRow?.DataBoundItem is not CategoriaDto categoria)
        {
            return;
        }

        _categoriaId = categoria.Id;
        txtNombre.Text = categoria.Name;
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        LimpiarEditor();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var dto = new GuardarCategoriaDto
            {
                Id = _categoriaId,
                Name = txtNombre.Text
            };

            var resultado = _categoriaId == 0
                ? await _servicioCategorias.CrearAsync(dto)
                : await _servicioCategorias.ActualizarAsync(dto);

            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarCategoriasAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al guardar una categoría");
            MostrarError("No se pudo guardar la categoría.");
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (_categoriaId == 0)
        {
            MostrarInformacion("Seleccione una categoría de la lista.");
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea eliminar la categoría seleccionada?",
            "Eliminar categoría",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resultado = await _servicioCategorias.EliminarAsync(_categoriaId);
            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarCategoriasAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al eliminar una categoría");
            MostrarError("No se pudo eliminar la categoría.");
        }
    }

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        LimpiarEditor();
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void LimpiarEditor()
    {
        _limpiando = true;
        _categoriaId = 0;
        dgvCategorias.CurrentCell = null;
        dgvCategorias.ClearSelection();
        txtNombre.Clear();
        _limpiando = false;
        txtNombre.Focus();
    }

    private static void MostrarResultado(ResultadoOperacion<CategoriaDto> resultado)
    {
        var mensaje = resultado.Exito
            ? resultado.Mensaje
            : string.Join(Environment.NewLine, resultado.Errores);

        if (resultado.Advertencias.Count > 0)
        {
            mensaje += Environment.NewLine + Environment.NewLine +
                       string.Join(Environment.NewLine, resultado.Advertencias);
        }

        MessageBox.Show(
            mensaje,
            resultado.Exito ? "Categorías" : "No se pudo completar la operación",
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
            resultado.Exito ? "Categorías" : "No se pudo completar la operación",
            MessageBoxButtons.OK,
            resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private static void MostrarError(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Categorías",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void MostrarInformacion(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Categorías",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

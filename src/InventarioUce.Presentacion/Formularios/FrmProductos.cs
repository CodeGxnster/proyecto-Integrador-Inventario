using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

public partial class FrmProductos : Form
{
    private readonly IServicioProductos _servicioProductos;
    private readonly IServicioCategorias _servicioCategorias;
    private readonly ISesionActual _sesionActual;
    private int _productoId;
    private bool _cargando;
    private bool _limpiando;

    public FrmProductos(
        IServicioProductos servicioProductos,
        IServicioCategorias servicioCategorias,
        ISesionActual sesionActual)
    {
        _servicioProductos = servicioProductos;
        _servicioCategorias = servicioCategorias;
        _sesionActual = sesionActual;
        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
    }

    private async void FrmProductos_Shown(object? sender, EventArgs e)
    {
        ConfigurarPermisos();
        await CargarCategoriasAsync();
        await BuscarAsync();
    }

    private async Task CargarCategoriasAsync()
    {
        try
        {
            var categorias = await _servicioCategorias.ListarAsync();

            var filtro = new List<CategoriaDto>
            {
                new() { Id = 0, Name = "Todas las categorías" }
            };
            filtro.AddRange(categorias);

            cmbFiltroCategoria.DataSource = filtro;
            cmbFiltroCategoria.DisplayMember = nameof(CategoriaDto.Name);
            cmbFiltroCategoria.ValueMember = nameof(CategoriaDto.Id);
            cmbFiltroCategoria.SelectedIndex = 0;

            cmbCategoriaEditor.DataSource = categorias.ToList();
            cmbCategoriaEditor.DisplayMember = nameof(CategoriaDto.Name);
            cmbCategoriaEditor.ValueMember = nameof(CategoriaDto.Id);

            if (cmbCategoriaEditor.Items.Count > 0)
            {
                cmbCategoriaEditor.SelectedIndex = 0;
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al cargar las categorías en productos");
            MostrarError("No se pudieron cargar las categorías.");
        }
    }

    private async Task BuscarAsync()
    {
        try
        {
            var categoriaId = ObtenerCategoriaFiltroSeleccionada();
            var filtro = new FiltroProductoDto
            {
                TextoBusqueda = txtBusqueda.Text,
                CategoryId = categoriaId > 0 ? categoriaId : null
            };

            var productos = await _servicioProductos.BuscarAsync(filtro);

            _cargando = true;
            dgvProductos.DataSource = productos.ToList();
            FormatearGrilla();
            _cargando = false;

            LimpiarEditor();
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al buscar productos");
            MostrarError("No se pudieron cargar los productos.");
        }
    }

    private void FormatearGrilla()
    {
        foreach (DataGridViewRow fila in dgvProductos.Rows)
        {
            if (fila.DataBoundItem is not ProductoDto producto)
            {
                continue;
            }

            fila.Cells["colEstado"].Value = producto.StockBajo
                ? "Existencia baja"
                : "Normal";

            if (producto.StockBajo)
            {
                fila.DefaultCellStyle.BackColor = TemaVisual.ColorFilaBaja;
                fila.DefaultCellStyle.ForeColor = TemaVisual.ColorTextoBaja;
            }
            else
            {
                fila.DefaultCellStyle.BackColor = TemaVisual.ColorTarjeta;
                fila.DefaultCellStyle.ForeColor = TemaVisual.ColorTexto;
            }
        }
    }

    private void ConfigurarPermisos()
    {
        var esAdministrador = _sesionActual.EsAdministrador;

        btnNuevo.Enabled = esAdministrador;
        btnGuardar.Enabled = esAdministrador;
        btnAjustar.Enabled = esAdministrador;
        btnEliminar.Enabled = esAdministrador;
        txtNombreProducto.ReadOnly = !esAdministrador;
        cmbCategoriaEditor.Enabled = esAdministrador;
        numPrecio.Enabled = esAdministrador;
        numStock.Enabled = esAdministrador;

        lblModo.Text = esAdministrador
            ? "Modo administración: puede crear, modificar, ajustar y eliminar productos."
            : "Modo consulta: su rol no permite modificar el catálogo.";
    }

    private void dgvProductos_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || _limpiando)
        {
            return;
        }

        if (dgvProductos.CurrentRow?.DataBoundItem is not ProductoDto producto)
        {
            return;
        }

        _productoId = producto.Id;
        txtNombreProducto.Text = producto.Name;
        cmbCategoriaEditor.SelectedValue = producto.CategoryId;
        numPrecio.Value = Math.Min(Math.Max(producto.Price, numPrecio.Minimum), numPrecio.Maximum);
        numStock.Value = Math.Min(Math.Max(producto.Stock, (int)numStock.Minimum), (int)numStock.Maximum);
    }

    private async void btnBuscar_Click(object? sender, EventArgs e)
    {
        await BuscarAsync();
    }

    private async void btnLimpiarFiltros_Click(object? sender, EventArgs e)
    {
        txtBusqueda.Clear();

        if (cmbFiltroCategoria.Items.Count > 0)
        {
            cmbFiltroCategoria.SelectedIndex = 0;
        }

        await BuscarAsync();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        LimpiarEditor();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (ObtenerCategoriaEditorSeleccionada() <= 0)
        {
            MostrarInformacion("Debe seleccionar una categoría para el producto.");
            return;
        }

        try
        {
            var dto = new GuardarProductoDto
            {
                Id = _productoId,
                Name = txtNombreProducto.Text,
                Price = numPrecio.Value,
                Stock = (int)numStock.Value,
                CategoryId = ObtenerCategoriaEditorSeleccionada()
            };

            var resultado = _productoId == 0
                ? await _servicioProductos.CrearAsync(dto)
                : await _servicioProductos.ActualizarAsync(dto);

            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await BuscarAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al guardar un producto");
            MostrarError("No se pudo guardar el producto.");
        }
    }

    private async void btnAjustar_Click(object? sender, EventArgs e)
    {
        if (_productoId == 0)
        {
            MostrarInformacion("Seleccione un producto de la lista.");
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea ajustar la existencia al valor indicado?",
            "Ajustar existencia",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resultado = await _servicioProductos.AjustarStockAsync(
                new AjusteStockDto
                {
                    ProductId = _productoId,
                    NuevoStock = (int)numStock.Value
                });

            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await BuscarAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al ajustar la existencia");
            MostrarError("No se pudo ajustar la existencia.");
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (_productoId == 0)
        {
            MostrarInformacion("Seleccione un producto de la lista.");
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea eliminar el producto seleccionado?",
            "Eliminar producto",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resultado = await _servicioProductos.EliminarAsync(_productoId);
            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await BuscarAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al eliminar un producto");
            MostrarError("No se pudo eliminar el producto.");
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void LimpiarEditor()
    {
        _limpiando = true;
        _productoId = 0;
        dgvProductos.CurrentCell = null;
        dgvProductos.ClearSelection();
        txtNombreProducto.Clear();
        numPrecio.Value = 0;
        numStock.Value = 0;

        if (cmbCategoriaEditor.Items.Count > 0)
        {
            cmbCategoriaEditor.SelectedIndex = 0;
        }

        _limpiando = false;
        txtNombreProducto.Focus();
    }

    private int ObtenerCategoriaFiltroSeleccionada()
    {
        return cmbFiltroCategoria.SelectedItem is CategoriaDto categoria
            ? categoria.Id
            : 0;
    }

    private int ObtenerCategoriaEditorSeleccionada()
    {
        return cmbCategoriaEditor.SelectedValue is int id ? id : 0;
    }

    private static void MostrarResultado(ResultadoOperacion<ProductoDto> resultado)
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
            resultado.Exito ? "Productos" : "No se pudo completar la operación",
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
            resultado.Exito ? "Productos" : "No se pudo completar la operación",
            MessageBoxButtons.OK,
            resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private static void MostrarError(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Productos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void MostrarInformacion(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Productos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

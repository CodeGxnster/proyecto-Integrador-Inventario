using InventarioUce.Comun.Resultados;
using InventarioUce.Comun.Seguridad;
using InventarioUce.Entidades.Dtos;
using InventarioUce.LogicaNegocio.Servicios;
using Serilog;

namespace InventarioUce.Presentacion.Formularios;

public partial class FrmPedidos : Form
{
    private readonly IServicioPedidos _servicioPedidos;
    private readonly IServicioClientes _servicioClientes;
    private readonly IServicioProductos _servicioProductos;
    private readonly ISesionActual _sesionActual;

    private readonly List<LineaPedidoDto> _lineas = new();
    private List<ClienteDto> _clientesActivos = new();
    private List<ClienteDto> _clientesEditor = new();

    private int _pedidoId;
    private bool _cargando;
    private bool _limpiando;

    public FrmPedidos(
        IServicioPedidos servicioPedidos,
        IServicioClientes servicioClientes,
        IServicioProductos servicioProductos,
        ISesionActual sesionActual)
    {
        _servicioPedidos = servicioPedidos;
        _servicioClientes = servicioClientes;
        _servicioProductos = servicioProductos;
        _sesionActual = sesionActual;
        InitializeComponent();
        TemaVisual.AplicarFormulario(this);
    }

    private async void FrmPedidos_Shown(object? sender, EventArgs e)
    {
        ConfigurarPermisos();
        await CargarCombosAsync();
        await BuscarPedidosAsync();
    }

    private async Task CargarCombosAsync()
    {
        try
        {
            var clientesTodos = await _servicioClientes.ListarAsync(null, false);
            var clientesFiltro = new List<ClienteDto>
            {
                new() { Id = 0, Name = "Todos los clientes" }
            };
            clientesFiltro.AddRange(clientesTodos);

            cmbClienteFiltro.DataSource = clientesFiltro;
            cmbClienteFiltro.DisplayMember = nameof(ClienteDto.Name);
            cmbClienteFiltro.ValueMember = nameof(ClienteDto.Id);
            cmbClienteFiltro.SelectedIndex = 0;

            _clientesActivos = (await _servicioClientes.ListarAsync(null, true)).ToList();
            _clientesEditor = new List<ClienteDto>(_clientesActivos);
            RebindClientesEditor();

            var productos = await _servicioProductos.BuscarAsync(new FiltroProductoDto());
            var opcionesProducto = productos
                .Select(producto => new ProductoOpcion
                {
                    Id = producto.Id,
                    Name = producto.Name,
                    Price = producto.Price,
                    Stock = producto.Stock,
                    DisplayName = $"{producto.Name} (stock {producto.Stock}) - {producto.Price:N2}"
                })
                .ToList();

            cmbProducto.DataSource = opcionesProducto;
            cmbProducto.DisplayMember = nameof(ProductoOpcion.DisplayName);
            cmbProducto.ValueMember = nameof(ProductoOpcion.Id);

            if (cmbProducto.Items.Count > 0)
            {
                cmbProducto.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al cargar los combos de pedidos");
            MostrarError("No se pudieron cargar los clientes o productos.");
        }
    }

    private void RebindClientesEditor()
    {
        cmbClienteEditor.DataSource = _clientesEditor.ToList();
        cmbClienteEditor.DisplayMember = nameof(ClienteDto.Name);
        cmbClienteEditor.ValueMember = nameof(ClienteDto.Id);

        if (cmbClienteEditor.Items.Count > 0)
        {
            cmbClienteEditor.SelectedIndex = 0;
        }
    }

    private void ConfigurarPermisos()
    {
        btnEliminar.Enabled = _sesionActual.EsAdministrador;

        lblModo.Text = _sesionActual.EsAdministrador
            ? "Puede crear, editar y eliminar pedidos."
            : "Puede crear, editar y consultar pedidos. No puede eliminarlos.";
    }

    private async Task BuscarPedidosAsync()
    {
        if (dtpDesde.Checked && dtpHasta.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
        {
            MostrarInformacion("La fecha desde no puede ser posterior a la fecha hasta.");
            return;
        }

        try
        {
            var clienteId = ObtenerClienteFiltroSeleccionado();
            var filtro = new FiltroPedidoDto
            {
                CustomerId = clienteId > 0 ? clienteId : null,
                FechaDesde = dtpDesde.Checked ? dtpDesde.Value.Date : null,
                FechaHasta = dtpHasta.Checked ? dtpHasta.Value.Date : null
            };

            var pedidos = await _servicioPedidos.BuscarAsync(filtro);

            _cargando = true;
            dgvPedidos.DataSource = pedidos.ToList();
            _cargando = false;

            LimpiarEditor();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al buscar pedidos");
            MostrarError("No se pudieron cargar los pedidos.");
        }
    }

    private async void dgvPedidos_SelectionChanged(object? sender, EventArgs e)
    {
        if (_cargando || _limpiando)
        {
            return;
        }

        if (dgvPedidos.CurrentRow?.DataBoundItem is not PedidoResumenDto pedido)
        {
            return;
        }

        try
        {
            _cargando = true;
            var detalle = await _servicioPedidos.ObtenerPorIdAsync(pedido.Id);

            if (detalle is null)
            {
                return;
            }

            _pedidoId = detalle.Id;
            await AsegurarClienteEnEditorAsync(detalle.CustomerId);

            cmbClienteEditor.SelectedValue = detalle.CustomerId;
            dtpFecha.Value = detalle.OrderDate;
            _lineas.Clear();
            _lineas.AddRange(detalle.Lineas);
            RefrescarLineas();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al cargar el detalle del pedido {Id}", pedido.Id);
            MostrarError("No se pudo cargar el detalle del pedido.");
        }
        finally
        {
            _cargando = false;
        }
    }

    private async Task AsegurarClienteEnEditorAsync(int clienteId)
    {
        if (_clientesEditor.Any(cliente => cliente.Id == clienteId))
        {
            return;
        }

        var cliente = await _servicioClientes.ObtenerPorIdAsync(clienteId);

        if (cliente is null)
        {
            return;
        }

        _clientesEditor.Add(cliente);
        RebindClientesEditor();
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        _ = BuscarPedidosAsync();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        LimpiarEditor();
    }

    private void btnAgregarLinea_Click(object? sender, EventArgs e)
    {
        if (cmbProducto.SelectedItem is not ProductoOpcion producto)
        {
            MostrarInformacion("Seleccione un producto.");
            return;
        }

        var cantidad = (int)numCantidad.Value;

        if (cantidad <= 0)
        {
            MostrarInformacion("La cantidad debe ser mayor que cero.");
            return;
        }

        var existente = _lineas.FirstOrDefault(linea => linea.ProductId == producto.Id);

        if (existente is not null)
        {
            existente.Quantity += cantidad;
            existente.UnitPrice = producto.Price;
            existente.Subtotal = existente.Quantity * existente.UnitPrice;
        }
        else
        {
            _lineas.Add(new LineaPedidoDto
            {
                ProductId = producto.Id,
                ProductName = producto.Name,
                Quantity = cantidad,
                UnitPrice = producto.Price,
                Subtotal = cantidad * producto.Price
            });
        }

        RefrescarLineas();
    }

    private void btnQuitarLinea_Click(object? sender, EventArgs e)
    {
        if (dgvLineas.CurrentRow is null || dgvLineas.CurrentRow.Index < 0)
        {
            MostrarInformacion("Seleccione una línea para quitar.");
            return;
        }

        var indice = dgvLineas.CurrentRow.Index;

        if (indice >= _lineas.Count)
        {
            return;
        }

        _lineas.RemoveAt(indice);
        RefrescarLineas();
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (cmbClienteEditor.SelectedValue is not int clienteId || clienteId <= 0)
        {
            MostrarInformacion("Seleccione un cliente para el pedido.");
            return;
        }

        if (_lineas.Count == 0)
        {
            MostrarInformacion("Agregue al menos una línea al pedido.");
            return;
        }

        try
        {
            var dto = new GuardarPedidoDto
            {
                Id = _pedidoId,
                CustomerId = clienteId,
                OrderDate = dtpFecha.Value,
                Lineas = _lineas
                    .Select(linea => new GuardarLineaPedidoDto
                    {
                        ProductId = linea.ProductId,
                        Quantity = linea.Quantity
                    })
                    .ToList()
            };

            var resultado = _pedidoId == 0
                ? await _servicioPedidos.CrearAsync(dto)
                : await _servicioPedidos.ActualizarAsync(dto);

            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarCombosAsync();
                await BuscarPedidosAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al guardar el pedido");
            MostrarError("No se pudo guardar el pedido.");
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (_pedidoId == 0)
        {
            MostrarInformacion("Seleccione un pedido de la lista.");
            return;
        }

        if (!_sesionActual.EsAdministrador)
        {
            MostrarError("Solo un administrador puede eliminar pedidos.");
            return;
        }

        var respuesta = MessageBox.Show(
            "¿Desea eliminar el pedido seleccionado? Las existencias se devolverán al inventario.",
            "Eliminar pedido",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resultado = await _servicioPedidos.EliminarAsync(_pedidoId);
            MostrarResultado(resultado);

            if (resultado.Exito)
            {
                await CargarCombosAsync();
                await BuscarPedidosAsync();
            }
        }
        catch (ExcepcionAutorizacion ex)
        {
            MostrarError(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error al eliminar el pedido {Id}", _pedidoId);
            MostrarError("No se pudo eliminar el pedido.");
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void RefrescarLineas()
    {
        dgvLineas.DataSource = null;
        dgvLineas.DataSource = _lineas.ToList();

        foreach (DataGridViewRow fila in dgvLineas.Rows)
        {
            if (fila.DataBoundItem is not LineaPedidoDto linea)
            {
                continue;
            }

            fila.Cells["colSubtotal"].Value = linea.Quantity * linea.UnitPrice;
        }

        var total = _lineas.Sum(linea => linea.Quantity * linea.UnitPrice);
        lblTotal.Text = $"Total: {total:N2}";
    }

    private void LimpiarEditor()
    {
        _limpiando = true;
        _pedidoId = 0;
        _lineas.Clear();
        dgvPedidos.CurrentCell = null;
        dgvPedidos.ClearSelection();
        dgvLineas.DataSource = null;
        lblTotal.Text = "Total: 0.00";
        dtpFecha.Value = DateTime.Now;
        numCantidad.Value = 1;

        _clientesEditor = new List<ClienteDto>(_clientesActivos);
        RebindClientesEditor();

        _limpiando = false;
    }

    private int ObtenerClienteFiltroSeleccionado()
    {
        return cmbClienteFiltro.SelectedItem is ClienteDto cliente
            ? cliente.Id
            : 0;
    }

    private static void MostrarResultado(ResultadoOperacion<PedidoDetalleDto> resultado)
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
            resultado.Exito ? "Pedidos" : "No se pudo completar la operación",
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
            resultado.Exito ? "Pedidos" : "No se pudo completar la operación",
            MessageBoxButtons.OK,
            resultado.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private static void MostrarError(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Pedidos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void MostrarInformacion(string mensaje)
    {
        MessageBox.Show(
            mensaje,
            "Pedidos",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private sealed class ProductoOpcion
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string DisplayName { get; set; } = string.Empty;
    }
}

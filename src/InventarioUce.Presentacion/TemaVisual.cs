using System.Drawing.Drawing2D;

namespace InventarioUce.Presentacion;

/// <summary>
/// Paleta y estilos visuales compartidos por los formularios.
/// </summary>
public static class TemaVisual
{
    public static readonly Color ColorFondo = Color.FromArgb(20, 24, 33);
    public static readonly Color ColorTarjeta = Color.FromArgb(28, 34, 46);
    public static readonly Color ColorTarjetaSecundaria = Color.FromArgb(36, 44, 58);
    public static readonly Color ColorTexto = Color.FromArgb(240, 243, 246);
    public static readonly Color ColorTextoSecundario = Color.FromArgb(156, 163, 175);
    public static readonly Color ColorBorde = Color.FromArgb(55, 65, 81);
    public static readonly Color ColorBotonPrimario = Color.FromArgb(55, 65, 81);
    public static readonly Color ColorBotonSecundario = Color.FromArgb(36, 44, 58);
    public static readonly Color ColorBotonExito = Color.FromArgb(22, 163, 74);
    public static readonly Color ColorBotonPeligro = Color.FromArgb(220, 38, 38);
    public static readonly Color ColorBotonAzul = Color.FromArgb(37, 99, 235);
    public static readonly Color ColorAdvertencia = Color.FromArgb(245, 158, 11);
    public static readonly Color ColorPeligro = Color.FromArgb(248, 113, 113);
    public static readonly Color ColorExito = Color.FromArgb(52, 211, 153);
    public static readonly Color ColorFilaBaja = Color.FromArgb(58, 47, 26);
    public static readonly Color ColorTextoBaja = Color.FromArgb(253, 224, 151);
    public static readonly Color ColorFilaInactiva = Color.FromArgb(35, 41, 54);

    public static readonly Font FuenteTitulo = new("Segoe UI", 13f, FontStyle.Bold);
    public static readonly Font FuenteTituloGrande = new("Segoe UI", 20f, FontStyle.Bold);
    public static readonly Font FuenteSubtitulo = new("Segoe UI", 11f, FontStyle.Bold);
    public static readonly Font FuenteNormal = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FuenteNormalNegrita = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FuentePequena = new("Segoe UI", 8.5f, FontStyle.Regular);
    public static readonly Font FuenteValor = new("Segoe UI", 22f, FontStyle.Bold);

    public static Button CrearBoton(string texto, bool esPrimario = true, int ancho = 130, int alto = 34)
    {
        var boton = new Button
        {
            Text = texto,
            Size = new Size(ancho, alto),
            Cursor = Cursors.Hand
        };

        AplicarEstiloBoton(boton, ColorBotonParaAccion(texto, esPrimario));
        return boton;
    }

    public static Panel CrearTarjeta(string titulo, out Label valor, out Label detalle)
    {
        var tarjeta = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ColorTarjeta,
            Padding = new Padding(18, 12, 18, 12),
            Margin = new Padding(6)
        };

        var contenido = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = ColorTarjeta
        };

        contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblTitulo = new Label
        {
            Text = titulo,
            Dock = DockStyle.Fill,
            ForeColor = ColorTextoSecundario,
            Font = FuenteNormal,
            BackColor = Color.Transparent
        };

        valor = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            ForeColor = ColorTexto,
            Font = FuenteValor,
            BackColor = Color.Transparent
        };

        detalle = new Label
        {
            Text = string.Empty,
            Dock = DockStyle.Fill,
            ForeColor = ColorTextoSecundario,
            Font = FuentePequena,
            BackColor = Color.Transparent
        };

        contenido.Controls.Add(lblTitulo, 0, 0);
        contenido.Controls.Add(valor, 0, 1);
        contenido.Controls.Add(detalle, 0, 2);
        tarjeta.Controls.Add(contenido);

        return tarjeta;
    }

    public static void AplicarFormulario(Form formulario)
    {
        formulario.BackColor = ColorFondo;
        formulario.ForeColor = ColorTexto;
        formulario.Font = FuenteNormal;
        AplicarControles(formulario.Controls);
    }

    public static void AplicarEstiloGrid(DataGridView grid)
    {
        grid.BackgroundColor = ColorTarjeta;
        grid.ForeColor = ColorTexto;
        grid.GridColor = ColorBorde;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.Font = FuenteNormal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTarjetaSecundaria;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
        grid.ColumnHeadersDefaultCellStyle.Font = FuenteNormalNegrita;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
        grid.DefaultCellStyle.BackColor = ColorTarjeta;
        grid.DefaultCellStyle.ForeColor = ColorTexto;
        grid.DefaultCellStyle.SelectionBackColor = ColorBotonPrimario;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        grid.RowTemplate.Height = 30;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 42);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = ColorTexto;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorBotonPrimario;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
    }

    public static void AplicarEstiloInput(TextBox texto)
    {
        texto.BackColor = ColorTarjetaSecundaria;
        texto.ForeColor = ColorTexto;
        texto.BorderStyle = BorderStyle.FixedSingle;
        texto.Font = FuenteNormal;
        texto.ReadOnlyChanged += (_, _) =>
        {
            texto.BackColor = texto.ReadOnly ? ColorFondo : ColorTarjetaSecundaria;
        };
    }

    public static void AplicarEstiloCombo(ComboBox combo)
    {
        combo.BackColor = ColorTarjetaSecundaria;
        combo.ForeColor = ColorTexto;
        combo.FlatStyle = FlatStyle.Flat;
        combo.Font = FuenteNormal;
    }

    public static void AplicarEstiloFecha(DateTimePicker fecha)
    {
        fecha.CalendarMonthBackground = ColorTarjetaSecundaria;
        fecha.CalendarForeColor = ColorTexto;
        fecha.CalendarTitleBackColor = ColorBotonPrimario;
        fecha.CalendarTitleForeColor = Color.White;
        fecha.Font = FuenteNormal;
    }

    public static void AplicarEstiloBoton(Button boton, Color colorFondo)
    {
        boton.FlatStyle = FlatStyle.Flat;
        boton.BackColor = colorFondo;
        boton.ForeColor = Color.White;
        boton.Font = FuenteNormalNegrita;
        boton.Cursor = Cursors.Hand;
        boton.UseVisualStyleBackColor = false;
        boton.FlatAppearance.BorderSize = 0;
        boton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(colorFondo, 0.15f);
        boton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(colorFondo, 0.15f);
        AplicarBordesRedondeados(boton);
    }

    public static Color ColorBotonParaAccion(string texto, bool esPrimario = true)
    {
        var accion = texto.ToLowerInvariant();

        if (accion.Contains("eliminar") || accion.Contains("quitar"))
        {
            return ColorBotonPeligro;
        }

        if (accion.Contains("guardar") ||
            accion.Contains("ingresar") ||
            accion.Contains("buscar") ||
            accion.Contains("actualizar") ||
            accion.Contains("agregar") ||
            accion.Contains("nuevo") ||
            accion.Contains("aceptar"))
        {
            return ColorBotonExito;
        }

        return ColorBotonAzul;
    }

    private static void AplicarControles(Control.ControlCollection controles)
    {
        foreach (Control control in controles)
        {
            switch (control)
            {
                case MenuStrip menu:
                    menu.BackColor = ColorTarjeta;
                    menu.ForeColor = ColorTexto;
                    menu.Renderer = new ToolStripProfessionalRenderer(new TemaColorTable());
                    AplicarColoresMenu(menu.Items);
                    break;

                case StatusStrip estado:
                    estado.BackColor = ColorTarjeta;
                    estado.ForeColor = ColorTextoSecundario;
                    estado.SizingGrip = false;
                    foreach (ToolStripItem elemento in estado.Items)
                    {
                        elemento.ForeColor = ColorTextoSecundario;
                    }
                    break;

                case DataGridView grid:
                    AplicarEstiloGrid(grid);
                    break;

                case TextBox texto:
                    AplicarEstiloInput(texto);
                    break;

                case ComboBox combo:
                    AplicarEstiloCombo(combo);
                    break;

                case NumericUpDown numero:
                    numero.BackColor = ColorTarjetaSecundaria;
                    numero.ForeColor = ColorTexto;
                    numero.BorderStyle = BorderStyle.FixedSingle;
                    numero.Font = FuenteNormal;
                    break;

                case DateTimePicker fecha:
                    AplicarEstiloFecha(fecha);
                    break;

                case Button boton:
                    AplicarEstiloBoton(boton, ColorBotonParaAccion(boton.Text));
                    break;

                case CheckBox check:
                    check.ForeColor = ColorTexto;
                    check.BackColor = Color.Transparent;
                    break;

                case Label etiqueta:
                    etiqueta.BackColor = Color.Transparent;
                    etiqueta.ForeColor = etiqueta.Font.Bold && etiqueta.Font.Size >= 11
                        ? ColorTexto
                        : ColorTextoSecundario;
                    break;

                case GroupBox grupo:
                    grupo.BackColor = ColorFondo;
                    grupo.ForeColor = ColorTexto;
                    break;

                case Panel panel:
                    panel.BackColor = ColorFondo;
                    break;
            }

            if (control.HasChildren)
            {
                AplicarControles(control.Controls);
            }
        }
    }

    public static void AplicarBordesRedondeados(Button boton)
    {
        void ActualizarRegion()
        {
            if (boton.Width <= 0 || boton.Height <= 0)
            {
                return;
            }

            const int radio = 10;
            var ruta = new GraphicsPath();

            try
            {
                ruta.AddArc(0, 0, radio * 2, radio * 2, 180, 90);
                ruta.AddArc(boton.Width - radio * 2 - 1, 0, radio * 2, radio * 2, 270, 90);
                ruta.AddArc(boton.Width - radio * 2 - 1, boton.Height - radio * 2 - 1, radio * 2, radio * 2, 0, 90);
                ruta.AddArc(0, boton.Height - radio * 2 - 1, radio * 2, radio * 2, 90, 90);
                ruta.CloseFigure();

                var regionAnterior = boton.Region;
                boton.Region = new Region(ruta);
                regionAnterior?.Dispose();
            }
            finally
            {
                ruta.Dispose();
            }
        }

        boton.Resize += (_, _) => ActualizarRegion();
        ActualizarRegion();
    }

    private static void AplicarColoresMenu(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            item.ForeColor = ColorTexto;

            if (item is ToolStripMenuItem menuItem && menuItem.HasDropDownItems)
            {
                AplicarColoresMenu(menuItem.DropDownItems);
            }
        }
    }

    private sealed class TemaColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => ColorTarjetaSecundaria;
        public override Color MenuItemBorder => ColorBorde;
        public override Color MenuBorder => ColorBorde;
        public override Color ToolStripDropDownBackground => ColorTarjeta;
        public override Color ImageMarginGradientBegin => ColorTarjeta;
        public override Color ImageMarginGradientMiddle => ColorTarjeta;
        public override Color ImageMarginGradientEnd => ColorTarjeta;
        public override Color MenuItemSelectedGradientBegin => ColorTarjetaSecundaria;
        public override Color MenuItemSelectedGradientEnd => ColorTarjetaSecundaria;
        public override Color MenuItemPressedGradientBegin => ColorBotonPrimario;
        public override Color MenuItemPressedGradientEnd => ColorBotonPrimario;
        public override Color SeparatorDark => ColorBorde;
        public override Color SeparatorLight => ColorBorde;
    }
}

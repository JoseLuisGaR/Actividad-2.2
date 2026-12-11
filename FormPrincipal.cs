using System.Text;

namespace Tarea22_Catalogo;

/// <summary>Ventana principal: elige el ejercicio, ejecuta la versión iterativa y la recursiva y muestra la traza.</summary>
public class FormPrincipal : Form
{
    public static readonly string[] Ejercicios =
        { "Factorial", "Fibonacci", "Torres de Hanoi", "Suma de arreglo", "Búsqueda lineal" };

    private readonly ComboBox cmbEjercicio = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox txtEntrada = new() { Width = 260 };
    private readonly TextBox txtBuscar = new() { Width = 80 };
    private readonly CheckBox chkTraza = new() { Text = "Mostrar traza (call stack)", Checked = true, AutoSize = true };
    private readonly Button btnEjecutar = new() { Text = "Ejecutar", Width = 100, Height = 30 };
    private readonly TextBox txtResultado = new()
    {
        Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
        Font = new Font("Consolas", 10f), Dock = DockStyle.Fill, BackColor = Color.White
    };
    private readonly Label lblAyuda = new() { AutoSize = true, ForeColor = Color.DimGray };

    public FormPrincipal()
    {
        Text = "Tarea 2.2 - Catálogo de ejercicios: iterativo vs. recursivo";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10f);

        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10), WrapContents = true };
        barra.Controls.Add(Etiqueta("Ejercicio:"));
        barra.Controls.Add(cmbEjercicio);
        barra.Controls.Add(Etiqueta("Entrada:"));
        barra.Controls.Add(txtEntrada);
        barra.Controls.Add(Etiqueta("Buscar:"));
        barra.Controls.Add(txtBuscar);
        barra.Controls.Add(chkTraza);
        barra.Controls.Add(btnEjecutar);
        barra.Controls.Add(lblAyuda);
        barra.SetFlowBreak(btnEjecutar, true);

        var contenedor = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 10, 10) };
        contenedor.Controls.Add(txtResultado);
        Controls.Add(contenedor);
        Controls.Add(barra);

        cmbEjercicio.Items.AddRange(Ejercicios);
        cmbEjercicio.SelectedIndexChanged += (_, _) => CambiarEjercicio();
        btnEjecutar.Click += (_, _) => Ejecutar();
        AcceptButton = btnEjecutar;
        cmbEjercicio.SelectedIndex = 0;
    }

    private static Label Etiqueta(string t) => new() { Text = t, AutoSize = true, Margin = new Padding(3, 7, 3, 3) };

    private void CambiarEjercicio()
    {
        int i = cmbEjercicio.SelectedIndex;
        txtBuscar.Enabled = i == 4;
        (txtEntrada.Text, txtBuscar.Text, lblAyuda.Text) = i switch
        {
            0 => ("5", "", "n entero entre 0 y 20 (20! cabe en long)."),
            1 => ("6", "", "n entero entre 0 y 30 (la recursión en árbol crece como 2^n)."),
            2 => ("3", "", "Número de discos entre 1 y 12."),
            3 => ("4, 8, 15, 16, 23, 42", "", "Arreglo de enteros separados por comas."),
            _ => ("4, 8, 15, 16, 23, 42", "15", "Arreglo separado por comas y valor a buscar."),
        };
    }

    /// <summary>Carga un caso (lo usa también el generador de capturas).</summary>
    public void Cargar(int ejercicio, string entrada, string buscar = "")
    {
        cmbEjercicio.SelectedIndex = ejercicio;
        txtEntrada.Text = entrada;
        txtBuscar.Text = buscar;
    }

    public void Ejecutar()
    {
        try
        {
            txtResultado.Text = Calcular(cmbEjercicio.SelectedIndex, txtEntrada.Text, txtBuscar.Text, chkTraza.Checked);
        }
        catch (FormatException ex)
        {
            txtResultado.Text = "Entrada no válida: " + ex.Message;
        }
    }

    private static int LeerEntero(string s, int min, int max)
    {
        if (!int.TryParse(s.Trim(), out int n) || n < min || n > max)
            throw new FormatException($"se esperaba un entero entre {min} y {max}.");
        return n;
    }

    private static int[] LeerArreglo(string s)
    {
        var partes = s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (partes.Length == 0) throw new FormatException("el arreglo está vacío.");
        return partes.Select(p => int.TryParse(p, out int v) ? v : throw new FormatException($"'{p}' no es un entero.")).ToArray();
    }

    /// <summary>Ejecuta ambas versiones, compara resultados y arma el texto de salida.</summary>
    public static string Calcular(int ejercicio, string entrada, string buscar, bool conTraza)
    {
        var t = new Tracer();
        var sb = new StringBuilder();
        string iter, rec;
        switch (ejercicio)
        {
            case 0:
            {
                int n = LeerEntero(entrada, 0, 20);
                iter = Catalogo.FactorialIter(n).ToString();
                rec = Catalogo.FactorialRec(n, t).ToString();
                sb.AppendLine($"Factorial de {n}");
                break;
            }
            case 1:
            {
                int n = LeerEntero(entrada, 0, 30);
                iter = Catalogo.FibonacciIter(n).ToString();
                rec = Catalogo.FibonacciRec(n, t).ToString();
                sb.AppendLine($"Fibonacci F({n})");
                break;
            }
            case 2:
            {
                int n = LeerEntero(entrada, 1, 12);
                var mi = Catalogo.HanoiIter(n);
                var mr = new List<(char, char)>();
                Catalogo.HanoiRec(n, 'A', 'B', 'C', mr, t);
                string F(List<(char, char)> m) => $"{m.Count} movimientos: " + string.Join(", ", m.Take(31).Select(x => $"{x.Item1}->{x.Item2}")) + (m.Count > 31 ? ", ..." : "");
                iter = F(mi);
                rec = F(mr);
                sb.AppendLine($"Torres de Hanoi con {n} discos (A origen, B auxiliar, C destino)");
                break;
            }
            case 3:
            {
                int[] a = LeerArreglo(entrada);
                iter = Catalogo.SumaIter(a).ToString();
                rec = Catalogo.SumaRec(a, 0, t).ToString();
                sb.AppendLine($"Suma de {{{string.Join(", ", a)}}}");
                break;
            }
            default:
            {
                int[] a = LeerArreglo(entrada);
                int obj = LeerEntero(buscar, int.MinValue, int.MaxValue);
                iter = Catalogo.BusquedaIter(a, obj).ToString();
                rec = Catalogo.BusquedaRec(a, obj, 0, t).ToString();
                sb.AppendLine($"Búsqueda lineal de {obj} en {{{string.Join(", ", a)}}}");
                break;
            }
        }
        sb.AppendLine(new string('=', 70));
        sb.AppendLine($"Resultado iterativo : {iter}");
        sb.AppendLine($"Resultado recursivo : {rec}");
        sb.AppendLine($"Coinciden           : {(iter == rec ? "SÍ" : "NO")}");
        sb.AppendLine($"Llamadas recursivas : {t.Llamadas}");
        sb.AppendLine($"Profundidad máxima  : {t.ProfundidadMax}");
        if (conTraza)
        {
            sb.AppendLine(new string('-', 70));
            sb.AppendLine("Traza de la pila de llamadas (-> entra, <- sale):");
            sb.Append(t.Sb);
        }
        return sb.ToString();
    }
}

/// <summary>Genera capturas PNG de los casos de prueba del reporte (sección 6).</summary>
internal static class Capturas
{
    public static void Generar(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        var casos = new (int ej, string ent, string bus, string nombre)[]
        {
            (0, "5", "", "01_factorial_5"),
            (1, "6", "", "02_fibonacci_6"),
            (2, "3", "", "03_hanoi_3"),
            (3, "4, 8, 15, 16, 23, 42", "", "04_suma"),
            (4, "4, 8, 15, 16, 23, 42", "15", "05_busqueda_15"),
            (4, "4, 8, 15, 16, 23, 42", "99", "06_busqueda_99"),
        };
        foreach (var c in casos)
        {
            using var f = new FormPrincipal();
            f.Show();
            f.Cargar(c.ej, c.ent, c.bus);
            f.Ejecutar();
            Application.DoEvents();
            using var bmp = new Bitmap(f.Width, f.Height);
            f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
            bmp.Save(Path.Combine(carpeta, c.nombre + ".png"));
            f.Close();
        }
    }
}

using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class ReservarWindow : Window
  {
    private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";
    private int usuarioId;
    private string correoUsuario;

    public ReservarWindow(int usuarioId, string correo)
    {
      InitializeComponent();
      this.usuarioId = usuarioId;
      this.correoUsuario = correo;
      CargarObras();
      CargarTiposAsiento();
    }

    private void CargarObras()
    {
      cmbObra.Items.Clear();
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT DISTINCT Titulo FROM Obras", con);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cmbObra.Items.Add(reader.GetString(0));
        }
      }
    }

    private void CargarTiposAsiento()
    {
      cmbAsiento.Items.Clear();
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT id_tipo_asiento, nombre FROM tipo_asiento", con);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cmbAsiento.Items.Add(new { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
        }
      }
    }

    private int ObtenerObraId(string titulo)
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Id FROM Obras WHERE Titulo = @Titulo", con);
        cmd.Parameters.AddWithValue("@Titulo", titulo);
        object result = cmd.ExecuteScalar();
        return (result != null) ? Convert.ToInt32(result) : -1;
      }
    }

    private int ObtenerFuncionId(string tituloObra, string fecha, string hora)
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand(@"
          SELECT Funciones.FuncionID FROM Funciones
          JOIN Obras ON Funciones.ObraID = Obras.Id
          WHERE Obras.Titulo = @Titulo AND Funciones.Fecha = @Fecha AND Funciones.Hora = @Hora", con);

        cmd.Parameters.AddWithValue("@Titulo", tituloObra);
        cmd.Parameters.AddWithValue("@Fecha", fecha);
        cmd.Parameters.AddWithValue("@Hora", hora);

        object result = cmd.ExecuteScalar();
        return (result != null) ? Convert.ToInt32(result) : -1;
      }
    }

    private decimal ObtenerPrecio(int funcionId, int tipoAsientoId)
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand(
          "SELECT Precio FROM funcion_tipo_asiento WHERE Id_funcion = @FuncionId AND id_tipo_asiento = @TipoAsientoId", con);
        cmd.Parameters.AddWithValue("@FuncionId", funcionId);
        cmd.Parameters.AddWithValue("@TipoAsientoId", tipoAsientoId);

        object result = cmd.ExecuteScalar();
        return (result != null) ? Convert.ToDecimal(result) : 0m;
      }
    }


    private (int capacidadDisponible, string nombreSala) ObtenerCapacidadYSala(int funcionId)
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand(@"
          SELECT S.Capacidad - ISNULL(SUM(R.Cantidad_asiento), 0) as Disponible, S.Nombre
          FROM Funciones F
          JOIN Obras O ON F.ObraID = O.Id
          JOIN Sala S ON F.Id_sala = S.Id_sala
          LEFT JOIN Reservaciones R ON R.FuncionId = F.FuncionId
          WHERE F.FuncionID = @FuncionId
          GROUP BY S.Capacidad, S.Nombre", con);

        cmd.Parameters.AddWithValue("@FuncionId", funcionId);
        SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
          int disponible = reader.GetInt32(0);
          string sala = reader.GetString(1);
          return (disponible, sala);
        }

        return (0, "Desconocida");
      }
    }

    //private void ValidarFormulario()
    //{
    //  btnConfirmar.IsEnabled =
    //    cmbObra.SelectedItem != null &&
    //    cmbFecha.SelectedItem != null &&
    //    cmbHora.SelectedItem != null &&
    //    int.TryParse(txtCantidad.Text, out int cantidad) &&
    //    cantidad > 0 &&
    //    !string.IsNullOrWhiteSpace(txtSala.Text);
    //}


    private void cmbObra_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      cmbFecha.Items.Clear();
      cmbHora.Items.Clear();

      if (cmbObra.SelectedItem == null) return;
      string titulo = cmbObra.SelectedItem.ToString();

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT DISTINCT Fecha FROM Funciones INNER JOIN Obras ON Funciones.ObraID = Obras.Id WHERE Titulo = @Titulo ORDER BY Fecha", con);
        cmd.Parameters.AddWithValue("@Titulo", titulo);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          DateTime fecha = Convert.ToDateTime(reader["Fecha"]);
          cmbFecha.Items.Add(fecha.ToString("yyyy-MM-dd"));
        }
      }
    }

    private void cmbFecha_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      cmbHora.Items.Clear();

      if (cmbObra.SelectedItem == null || cmbFecha.SelectedItem == null) return;

      string titulo = cmbObra.SelectedItem.ToString();
      string fecha = cmbFecha.SelectedItem.ToString();

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Hora FROM Funciones INNER JOIN Obras ON Funciones.ObraID = Obras.Id WHERE Titulo = @Titulo AND Fecha = @Fecha", con);
        cmd.Parameters.AddWithValue("@Titulo", titulo);
        cmd.Parameters.AddWithValue("@Fecha", fecha);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cmbHora.Items.Add(reader["Hora"].ToString());
        }
      }
    }

    //private void cmbHora_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //  txtSala.Text = "";

    //  if (cmbObra.SelectedItem == null || cmbFecha.SelectedItem == null || cmbHora.SelectedItem == null)
    //    return;

    //  string titulo = cmbObra.SelectedItem.ToString();
    //  string fecha = cmbFecha.SelectedItem.ToString();
    //  string hora = cmbHora.SelectedItem.ToString();

    //  int funcionId = ObtenerFuncionId(titulo, fecha, hora);
    //  if (funcionId == -1) return;

    //  var (disponible, sala) = ObtenerCapacidadYSala(funcionId);
    //  txtSala.Text = $"Sala: {sala} ({disponible} disponibles)";

    //  //if (disponible > 0)
    //  //  btnConfirmar.IsEnabled = true;
    //  //else
    //  //  MessageBox.Show("No hay asientos disponibles para esta función.", "Capacidad completa", MessageBoxButton.OK, MessageBoxImage.Warning);
    //}

    private void btnCerrar_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }

    private void btnAumentar_Click(object sender, RoutedEventArgs e)
    {
      int cantidad = int.TryParse(txtCantidad.Text, out int n) ? n : 1;
      txtCantidad.Text = (cantidad + 1).ToString();
    }

    private void btnDisminuir_Click(object sender, RoutedEventArgs e)
    {
      int cantidad = int.TryParse(txtCantidad.Text, out int n) ? n : 1;
      if (cantidad > 1) txtCantidad.Text = (cantidad - 1).ToString();
    }

    private void ConfirmarReservacion_Click(object sender, RoutedEventArgs e)
    {
      string tituloObra = cmbObra.SelectedItem?.ToString();
      string fecha = cmbFecha.SelectedItem?.ToString();
      string hora = cmbHora.SelectedItem?.ToString();

      dynamic tipoAsiento = cmbAsiento.SelectedItem;
      int tipoAsientoId = tipoAsiento?.Id ?? -1;
      int cantidad = int.TryParse(txtCantidad.Text, out int n) ? n : 1;

      if (string.IsNullOrWhiteSpace(tituloObra) || string.IsNullOrWhiteSpace(fecha) ||
          string.IsNullOrWhiteSpace(hora) || tipoAsientoId == -1)
      {
        MessageBox.Show("Por favor, completa todos los campos.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
      }

      int funcionId = ObtenerFuncionId(tituloObra, fecha, hora);
      if (funcionId == -1)
      {
        MessageBox.Show("No se encontró la función.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return;
      }

      var (capacidadDisponible, sala) = ObtenerCapacidadYSala(funcionId);
      if (cantidad > capacidadDisponible)
      {
        MessageBox.Show($"Solo hay {capacidadDisponible} asientos disponibles para esta función.", "Capacidad insuficiente", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
      }

      decimal precioUnitario = ObtenerPrecio(funcionId, tipoAsientoId);
      decimal total = precioUnitario * cantidad;

      // Mostrar resumen
      string resumen = $"Resumen de tu reserva:\n" +
                       $"- Obra: {tituloObra}\n" +
                       $"- Sala: {sala}\n" +
                       $"- Fecha: {fecha}\n" +
                       $"- Hora: {hora}\n" +
                       $"- Tipo de asiento: {tipoAsiento.Nombre}\n" +
                       $"- Cantidad: {cantidad}\n" +
                       $"- Precio unitario: RD${precioUnitario:F2}\n" +
                       $"- Total a pagar: RD${total:F2}\n\n" +
                       $"¿Deseas confirmar y pagar ahora?";

      var confirm = MessageBox.Show(resumen, "Confirmar Reserva", MessageBoxButton.YesNo, MessageBoxImage.Question);
      if (confirm != MessageBoxResult.Yes) return;

      int reservaId;

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand(
          "INSERT INTO Reservaciones (TipoAsientoId, UsuarioId, FuncionId, Cantidad_asiento, Fecha_reservacion) VALUES (@TipoAsientoId, @UsuarioId, @FuncionId, @Cantidad, @Fecha)",
          con);

        cmd.Parameters.AddWithValue("@TipoAsientoId", tipoAsientoId);
        cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
        cmd.Parameters.AddWithValue("@FuncionId", funcionId);
        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
        cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);
        //cmd.ExecuteNonQuery();

        cmd.CommandText += "; SELECT SCOPE_IDENTITY();";
        reservaId = Convert.ToInt32(cmd.ExecuteScalar());

        // Insertar pago
        SqlCommand pagoCmd = new SqlCommand(
          "INSERT INTO Pago (Id_reservacion, Monto) VALUES (@ReservaId, @Monto)", con);
        pagoCmd.Parameters.AddWithValue("@ReservaId", reservaId);
        pagoCmd.Parameters.AddWithValue("@Monto", total);
        pagoCmd.ExecuteNonQuery();
      }

      MessageBox.Show("¡Reservación guardada exitosamente!", "Confirmación", MessageBoxButton.OK, MessageBoxImage.Information);
      MainWindow ventana = new MainWindow(correoUsuario, usuarioId.ToString());
      this.Close();
      ventana.Show();
    }
  }
}


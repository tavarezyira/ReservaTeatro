using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;

namespace ReservaTeatro
{
  public partial class ConsultarWindow : Window
  {
    private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";

    private int usuarioId;
    private string correoUsuario;

    public ConsultarWindow(int usuarioId, string correo)
    {
      InitializeComponent();
      this.usuarioId = usuarioId;
      this.correoUsuario = correo;
      CargarReservas();
    }

    private void CargarReservas()
    {
      var reservas = new List<Reserva>();

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Obras.Titulo, Funciones.Fecha, Funciones.Hora, tipo_asiento.nombre as TipoAsiento, Reservaciones.Cantidad_asiento, Sala.Nombre as Sala " +
          "FROM Reservaciones " +
          "inner join Funciones on Reservaciones.FuncionId = Funciones.FuncionID " +
          "inner join Obras on Funciones.ObraId = Obras.Id " +
          "inner join tipo_asiento on Reservaciones.TipoAsientoId = tipo_asiento.id_tipo_asiento " +
          "inner join Sala on Funciones.Id_sala = Sala.Id_sala " +
          "WHERE Reservaciones.UsuarioId = @UsuarioId " +
          "ORDER BY Fecha, Hora", con);

        cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
        SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
          reservas.Add(new Reserva
          {
            Obra = reader["Titulo"].ToString(),
            Fecha = Convert.ToDateTime(reader["Fecha"]).ToString("yyyy-MM-dd"),
            Hora = reader["Hora"].ToString(),
            TipoAsiento = reader["TipoAsiento"].ToString(),
            Cantidad = Convert.ToInt32(reader["Cantidad_asiento"]),
            Sala = reader["Sala"].ToString()
          });
        }
      }

      if (reservas.Count == 0)
      {
        MessageBox.Show("No hay reservaciones", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
      }

      dgReservas.ItemsSource = reservas;
    }

    private void btnVolver_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }
  }

  public class Reserva
  {
    public string Obra { get; set; }
    public string Fecha { get; set; }
    public string Hora { get; set; }
    public string TipoAsiento { get; set; }
    public int Cantidad { get; set; }
    public string Sala { get; set; }
  }
}


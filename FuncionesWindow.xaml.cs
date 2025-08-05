using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class FuncionesWindow : Window
  {
    private readonly int obraId;
    private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";

    public FuncionesWindow(int obraId)
    {
      InitializeComponent();
      this.obraId = obraId;
      CargarSalas();
      CargarFunciones();
    }

    private void CargarSalas()
    {
      using SqlConnection con = new SqlConnection(connectionString);
      con.Open();
      SqlDataAdapter da = new SqlDataAdapter("SELECT Id_sala, Nombre FROM Sala", con);
      DataTable dt = new DataTable();
      da.Fill(dt);
      cbSala.ItemsSource = dt.DefaultView;
    }

    private void CargarFunciones()
    {
      using SqlConnection con = new SqlConnection(connectionString);
      con.Open();
      string query = @"
        SELECT f.FuncionID, f.Fecha, f.Hora, s.Nombre AS SalaNombre, f.Id_sala
        FROM Funciones f
        INNER JOIN Sala s ON f.Id_sala = s.Id_sala
        WHERE f.ObraID = @ObraID";
      SqlDataAdapter da = new SqlDataAdapter(query, con);
      da.SelectCommand.Parameters.AddWithValue("@ObraID", obraId);
      DataTable dt = new DataTable();
      da.Fill(dt);
      dgFunciones.ItemsSource = dt.DefaultView;
    }

    private void btnAgregarFuncion_Click(object sender, RoutedEventArgs e)
    {
      if (dpFuncionFecha.SelectedDate == null || string.IsNullOrWhiteSpace(txtFuncionHora.Text) || cbSala.SelectedValue == null ||
      string.IsNullOrWhiteSpace(txtPrecioGeneral.Text) || string.IsNullOrWhiteSpace(txtPrecioBalcon.Text) || string.IsNullOrWhiteSpace(txtPrecioVIP.Text))
      {
        MessageBox.Show("Por favor completa todos los campos.");
        return;
      }

      string fecha = dpFuncionFecha.SelectedDate.Value.ToString("yyyy-MM-dd");
      string hora = txtFuncionHora.Text;
      int salaId = Convert.ToInt32(cbSala.SelectedValue);
      decimal precioGeneral = Convert.ToDecimal(txtPrecioGeneral.Text);
      decimal precioBalcon = Convert.ToDecimal(txtPrecioBalcon.Text);
      decimal precioVIP = Convert.ToDecimal(txtPrecioVIP.Text);

      using SqlConnection con = new SqlConnection(connectionString);
      con.Open();

      // Insertar la función y obtener el ID generado
      SqlCommand cmd = new SqlCommand(@"
    INSERT INTO Funciones (ObraID, Fecha, Hora, Id_sala)
    VALUES (@ObraID, @Fecha, @Hora, @SalaID);
    SELECT SCOPE_IDENTITY();", con);

      cmd.Parameters.AddWithValue("@ObraID", obraId);
      cmd.Parameters.AddWithValue("@Fecha", fecha);
      cmd.Parameters.AddWithValue("@Hora", hora);
      cmd.Parameters.AddWithValue("@SalaID", salaId);

      int funcionId = Convert.ToInt32(cmd.ExecuteScalar());

      // Insertar los precios por tipo de asiento
      SqlCommand cmdPrecio = new SqlCommand(@"
    INSERT INTO funcion_tipo_asiento (Id_funcion, Id_tipo_asiento, Precio)
    VALUES 
      (@FuncionID, 1, @PrecioGeneral),
      (@FuncionID, 2, @PrecioBalcon),
      (@FuncionID, 3, @PrecioVIP);", con);

      cmdPrecio.Parameters.AddWithValue("@FuncionID", funcionId);
      cmdPrecio.Parameters.AddWithValue("@PrecioGeneral", precioGeneral);
      cmdPrecio.Parameters.AddWithValue("@PrecioBalcon", precioBalcon);
      cmdPrecio.Parameters.AddWithValue("@PrecioVIP", precioVIP);

      cmdPrecio.ExecuteNonQuery();

      MessageBox.Show("Función y precios agregados correctamente.");
      LimpiarCampos();
      CargarFunciones();
    }

    private void btnEditarFuncion_Click(object sender, RoutedEventArgs e)
    {
      if (dgFunciones.SelectedItem is not DataRowView row)
      {
        MessageBox.Show("Selecciona una función para editar.");
        return;
      }

      if (dpFuncionFecha.SelectedDate == null || string.IsNullOrWhiteSpace(txtFuncionHora.Text) || cbSala.SelectedValue == null ||
          string.IsNullOrWhiteSpace(txtPrecioGeneral.Text) || string.IsNullOrWhiteSpace(txtPrecioBalcon.Text) || string.IsNullOrWhiteSpace(txtPrecioVIP.Text))
      {
        MessageBox.Show("Por favor completa todos los campos.");
        return;
      }

      int funcionId = Convert.ToInt32(row["FuncionID"]);
      string fecha = dpFuncionFecha.SelectedDate.Value.ToString("yyyy-MM-dd");
      string hora = txtFuncionHora.Text;
      int salaId = Convert.ToInt32(cbSala.SelectedValue);
      decimal precioGeneral = Convert.ToDecimal(txtPrecioGeneral.Text);
      decimal precioBalcon = Convert.ToDecimal(txtPrecioBalcon.Text);
      decimal precioVIP = Convert.ToDecimal(txtPrecioVIP.Text);

      using SqlConnection con = new SqlConnection(connectionString);
      con.Open();

      // Actualizar la función
      SqlCommand cmd = new SqlCommand("UPDATE Funciones SET Fecha = @Fecha, Hora = @Hora, Id_sala = @SalaID WHERE FuncionID = @FuncionID", con);
      cmd.Parameters.AddWithValue("@Fecha", fecha);
      cmd.Parameters.AddWithValue("@Hora", hora);
      cmd.Parameters.AddWithValue("@SalaID", salaId);
      cmd.Parameters.AddWithValue("@FuncionID", funcionId);
      cmd.ExecuteNonQuery();

      // Verificar si ya existen precios
      SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM funcion_tipo_asiento WHERE Id_funcion = @FuncionID", con);
      checkCmd.Parameters.AddWithValue("@FuncionID", funcionId);
      int count = (int)checkCmd.ExecuteScalar();

      if (count > 0)
      {
        // Actualizar precios existentes
        SqlCommand updateCmd = new SqlCommand(@"
      UPDATE funcion_tipo_asiento SET Precio = @PrecioGeneral WHERE Id_funcion = @FuncionID AND Id_tipo_asiento = 1;
      UPDATE funcion_tipo_asiento SET Precio = @PrecioBalcon WHERE Id_funcion = @FuncionID AND Id_tipo_asiento = 2;
      UPDATE funcion_tipo_asiento SET Precio = @PrecioVIP WHERE Id_funcion = @FuncionID AND Id_tipo_asiento = 3;
    ", con);
        updateCmd.Parameters.AddWithValue("@FuncionID", funcionId);
        updateCmd.Parameters.AddWithValue("@PrecioGeneral", precioGeneral);
        updateCmd.Parameters.AddWithValue("@PrecioBalcon", precioBalcon);
        updateCmd.Parameters.AddWithValue("@PrecioVIP", precioVIP);
        updateCmd.ExecuteNonQuery();
      }
      else
      {
        // Insertar si no existían
        SqlCommand insertCmd = new SqlCommand(@"
      INSERT INTO funcion_tipo_asiento (Id_funcion, Id_tipo_asiento, Precio)
      VALUES 
        (@FuncionID, 1, @PrecioGeneral),
        (@FuncionID, 2, @PrecioBalcon),
        (@FuncionID, 3, @PrecioVIP);
    ", con);
        insertCmd.Parameters.AddWithValue("@FuncionID", funcionId);
        insertCmd.Parameters.AddWithValue("@PrecioGeneral", precioGeneral);
        insertCmd.Parameters.AddWithValue("@PrecioBalcon", precioBalcon);
        insertCmd.Parameters.AddWithValue("@PrecioVIP", precioVIP);
        insertCmd.ExecuteNonQuery();
      }

      MessageBox.Show("Función y precios actualizados correctamente.");
      LimpiarCampos();
      CargarFunciones();
    }

    private void btnEliminarFuncion_Click(object sender, RoutedEventArgs e)
    {
      if (dgFunciones.SelectedItem is not DataRowView row)
      {
        MessageBox.Show("Selecciona una función para eliminar.");
        return;
      }

      int funcionId = Convert.ToInt32(row["FuncionID"]);
      var result = MessageBox.Show("¿Seguro que deseas eliminar esta función?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);

      if (result == MessageBoxResult.Yes)
      {
        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand("DELETE FROM Funciones WHERE FuncionID = @FuncionID", con);
        cmd.Parameters.AddWithValue("@FuncionID", funcionId);
        cmd.ExecuteNonQuery();

        MessageBox.Show("Función eliminada.");
        LimpiarCampos();
        CargarFunciones();
      }
    }

    private void dgFunciones_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (dgFunciones.SelectedItem is DataRowView row)
      {
        dpFuncionFecha.SelectedDate = DateTime.TryParse(row["Fecha"].ToString(), out var fecha) ? fecha : (DateTime?)null;
        txtFuncionHora.Text = row["Hora"].ToString();
        cbSala.SelectedValue = row["Id_sala"];

        int funcionId = Convert.ToInt32(row["FuncionID"]);

        using SqlConnection con = new SqlConnection(connectionString);
        con.Open();

        SqlCommand cmd = new SqlCommand(@"
      SELECT Id_tipo_asiento, Precio 
      FROM funcion_tipo_asiento 
      WHERE Id_funcion = @FuncionID", con);
        cmd.Parameters.AddWithValue("@FuncionID", funcionId);

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          int tipo = reader.GetInt32(0);
          decimal precio = reader.GetDecimal(1);

          switch (tipo)
          {
            case 1:
              txtPrecioGeneral.Text = precio.ToString("F2");
              break;
            case 2:
              txtPrecioBalcon.Text = precio.ToString("F2");
              break;
            case 3:
              txtPrecioVIP.Text = precio.ToString("F2");
              break;
          }
        }
      }
    }

    private void GuardarYVolver_Click(object sender, RoutedEventArgs e)
    {
      AdminWindow adminWindow = new AdminWindow();
      this.Close();
      adminWindow.Show();
    }

    private void LimpiarCampos()
    {
      dpFuncionFecha.SelectedDate = null;
      txtFuncionHora.Clear();
      cbSala.SelectedIndex = -1;
      txtPrecioGeneral.Clear();
      txtPrecioBalcon.Clear();
      txtPrecioVIP.Clear();
    }
  }
}

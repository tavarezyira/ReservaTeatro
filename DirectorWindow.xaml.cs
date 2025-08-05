using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class DirectorWindow : Window
  {
    private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";

    public DirectorWindow()
    {
      InitializeComponent();
      CargarDirectores();
      CargarNacionalidades();
    }

    private void CargarDirectores()
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Director", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        dgDirectores.ItemsSource = dt.DefaultView;
      }
    }

    private void CargarNacionalidades()
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT id_nacionalidad, Nombre FROM Nacionalidad", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        cbNacionalidad.ItemsSource = dt.DefaultView;
        cbNacionalidad.DisplayMemberPath = "Nombre";
        cbNacionalidad.SelectedValuePath = "id_nacionalidad";
      }
    }

    private void btnAgregar_Click(object sender, RoutedEventArgs e)
    {
      string nombre = txtNombre.Text;
      string apellido = txtApellido.Text;
      string sexo = (cbSexo.SelectedItem as ComboBoxItem)?.Content.ToString();
      DateTime? fechaNacimiento = dpFechaNacimiento.SelectedDate;
      int? idNacionalidad = cbNacionalidad.SelectedValue as int?;

      if (nombre == "" || apellido == "" || sexo == null || fechaNacimiento == null || idNacionalidad == null)
      {
        MessageBox.Show("Completa todos los campos.");
        return;
      }

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand(
          "INSERT INTO Director (Id_nacionalidad, Nombre, Apellido, Sexo, Fecha_Nacimiento) " +
          "VALUES (@Id_nacionalidad, @Nombre, @Apellido, @Sexo, @Fecha_Nacimiento)", con);

        cmd.Parameters.AddWithValue("@Id_nacionalidad", idNacionalidad);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Apellido", apellido);
        cmd.Parameters.AddWithValue("@Sexo", sexo);
        cmd.Parameters.AddWithValue("@Fecha_Nacimiento", fechaNacimiento.Value);
        cmd.ExecuteNonQuery();
      }

      MessageBox.Show("Director agregado correctamente.");
      LimpiarCampos();
      CargarDirectores();
    }

    private void btnEditar_Click(object sender, RoutedEventArgs e)
    {
      if (dgDirectores.SelectedItem is DataRowView row)
      {
        int idDirector = Convert.ToInt32(row["Id_director"]);
        string nombre = txtNombre.Text;
        string apellido = txtApellido.Text;
        string sexo = (cbSexo.SelectedItem as ComboBoxItem)?.Content.ToString();
        DateTime? fechaNacimiento = dpFechaNacimiento.SelectedDate;
        int? idNacionalidad = cbNacionalidad.SelectedValue as int?;

        if (nombre == "" || apellido == "" || sexo == null || fechaNacimiento == null || idNacionalidad == null)
        {
          MessageBox.Show("Completa todos los campos.");
          return;
        }

        using (SqlConnection con = new SqlConnection(connectionString))
        {
          con.Open();
          SqlCommand cmd = new SqlCommand(
            "UPDATE Director SET Id_nacionalidad = @Id_nacionalidad, Nombre = @Nombre, Apellido = @Apellido, Sexo = @Sexo, Fecha_Nacimiento = @Fecha_Nacimiento " +
            "WHERE Id_director = @Id_director", con);

          cmd.Parameters.AddWithValue("@Id_director", idDirector);
          cmd.Parameters.AddWithValue("@Id_nacionalidad", idNacionalidad);
          cmd.Parameters.AddWithValue("@Nombre", nombre);
          cmd.Parameters.AddWithValue("@Apellido", apellido);
          cmd.Parameters.AddWithValue("@Sexo", sexo);
          cmd.Parameters.AddWithValue("@Fecha_Nacimiento", fechaNacimiento.Value);
          cmd.ExecuteNonQuery();
        }

        MessageBox.Show("Director actualizado.");
        LimpiarCampos();
        CargarDirectores();
      }
    }

    private void btnEliminar_Click(object sender, RoutedEventArgs e)
    {
      if (dgDirectores.SelectedItem is DataRowView row)
      {
        int idDirector = Convert.ToInt32(row["Id_director"]);

        var resultado = MessageBox.Show("¿Seguro que deseas eliminar este director?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (resultado == MessageBoxResult.Yes)
        {
          using (SqlConnection con = new SqlConnection(connectionString))
          {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Director WHERE Id_director = @Id_director", con);
            cmd.Parameters.AddWithValue("@Id_director", idDirector);
            cmd.ExecuteNonQuery();
          }

          MessageBox.Show("Director eliminado.");
          LimpiarCampos();
          CargarDirectores();
        }
      }
    }

    private void dgDirectores_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (dgDirectores.SelectedItem is DataRowView row)
      {
        txtNombre.Text = row["Nombre"].ToString();
        txtApellido.Text = row["Apellido"].ToString();
        dpFechaNacimiento.SelectedDate = Convert.ToDateTime(row["Fecha_Nacimiento"]);
        cbSexo.SelectedIndex = row["Sexo"].ToString() == "M" ? 0 : 1;
        cbNacionalidad.SelectedValue = Convert.ToInt32(row["Id_nacionalidad"]);
      }
    }

    private void btnVolver_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }

    private void LimpiarCampos()
    {
      txtNombre.Clear();
      txtApellido.Clear();
      dpFechaNacimiento.SelectedDate = null;
      cbSexo.SelectedIndex = -1;
      cbNacionalidad.SelectedIndex = -1;
    }
  }
}


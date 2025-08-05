using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class ActorWindow : Window
  {
    private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";

    public ActorWindow()
    {
      InitializeComponent();
      CargarActores();
      CargarNacionalidades();
    }

    private void CargarActores()
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Actor", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        dgActores.ItemsSource = dt.DefaultView;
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
          "INSERT INTO Actor (Id_nacionalidad, Nombre, Apellido, Sexo, Fecha_Nacimiento) " +
          "VALUES (@Id_nacionalidad, @Nombre, @Apellido, @Sexo, @Fecha_Nacimiento)", con);

        cmd.Parameters.AddWithValue("@Id_nacionalidad", idNacionalidad);
        cmd.Parameters.AddWithValue("@Nombre", nombre);
        cmd.Parameters.AddWithValue("@Apellido", apellido);
        cmd.Parameters.AddWithValue("@Sexo", sexo);
        cmd.Parameters.AddWithValue("@Fecha_Nacimiento", fechaNacimiento.Value);
        cmd.ExecuteNonQuery();
      }

      MessageBox.Show("Actor agregado correctamente.");
      LimpiarCampos();
      CargarActores();
    }

    private void btnEditar_Click(object sender, RoutedEventArgs e)
    {
      if (dgActores.SelectedItem is DataRowView row)
      {
        int idActor = Convert.ToInt32(row["Id_actor"]);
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
            "UPDATE Actor SET Id_nacionalidad = @Id_nacionalidad, Nombre = @Nombre, Apellido = @Apellido, Sexo = @Sexo, Fecha_Nacimiento = @Fecha_Nacimiento " +
            "WHERE Id_actor = @Id_actor", con);

          cmd.Parameters.AddWithValue("@Id_actor", idActor);
          cmd.Parameters.AddWithValue("@Id_nacionalidad", idNacionalidad);
          cmd.Parameters.AddWithValue("@Nombre", nombre);
          cmd.Parameters.AddWithValue("@Apellido", apellido);
          cmd.Parameters.AddWithValue("@Sexo", sexo);
          cmd.Parameters.AddWithValue("@Fecha_Nacimiento", fechaNacimiento.Value);
          cmd.ExecuteNonQuery();
        }

        MessageBox.Show("Actor actualizado.");
        LimpiarCampos();
        CargarActores();
      }
    }

    private void btnEliminar_Click(object sender, RoutedEventArgs e)
    {
      if (dgActores.SelectedItem is DataRowView row)
      {
        int idActor = Convert.ToInt32(row["Id_actor"]);

        var resultado = MessageBox.Show("¿Seguro que deseas eliminar este actor?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (resultado == MessageBoxResult.Yes)
        {
          using (SqlConnection con = new SqlConnection(connectionString))
          {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Actor WHERE Id_actor = @Id_actor", con);
            cmd.Parameters.AddWithValue("@Id_actor", idActor);
            cmd.ExecuteNonQuery();
          }

          MessageBox.Show("Actor eliminado.");
          LimpiarCampos();
          CargarActores();
        }
      }
    }

    private void dgActores_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (dgActores.SelectedItem is DataRowView row)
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

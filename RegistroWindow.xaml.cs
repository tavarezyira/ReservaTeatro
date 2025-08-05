using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class RegistroWindow : Window
  {
    public RegistroWindow()
    {
      InitializeComponent();
      CargarNacionalidades();
    }

    private void CargarNacionalidades()
    {
      try
      {
        using (SqlConnection conexion = ConexionDB.ObtenerConexion())
        {
          conexion.Open();
          string consulta = "SELECT Id_nacionalidad, Nombre FROM Nacionalidad";
          SqlCommand comando = new SqlCommand(consulta, conexion);
          SqlDataReader reader = comando.ExecuteReader();
          while (reader.Read())
          {
            cmbNacionalidad.Items.Add(new ComboBoxItem
            {
              Content = reader["Nombre"].ToString(),
              Tag = reader["Id_nacionalidad"]
            });
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show("Error al cargar nacionalidades: " + ex.Message);
      }
    }

    private void btnRegistrar_Click(object sender, RoutedEventArgs e)
    {
      string nombre = txtNombre.Text.Trim();
      string apellido = txtApellido.Text.Trim();
      string correo = txtCorreo.Text.Trim();
      string contrasena = txtContrasena.Password;
      string sexo = (cmbSexo.SelectedItem as ComboBoxItem)?.Content.ToString();
      DateTime? fechaNacimiento = dpFechaNacimiento.SelectedDate;
      string telefono = txtTelefono.Text.Trim();

      int idNacionalidad = (cmbNacionalidad.SelectedItem is ComboBoxItem item)
                           ? Convert.ToInt32(item.Tag)
                           : -1;

      // Validación
      if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) ||
          string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena) ||
          string.IsNullOrWhiteSpace(sexo) || !fechaNacimiento.HasValue ||
          string.IsNullOrWhiteSpace(telefono) || idNacionalidad == -1)
      {
        MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return;
      }

      try
      {
        using (SqlConnection conexion = ConexionDB.ObtenerConexion())
        {
          conexion.Open();
          string consulta = @"INSERT INTO Usuarios 
            (Nombre, Apellido, Correo, Contrasena, EsAdmin, Sexo, Fecha_Nacimiento, Telefono, Id_Nacionalidad) 
            VALUES (@nombre, @apellido, @correo, @contrasena, 0, @sexo, @fechaNacimiento, @telefono, @idNacionalidad)";

          SqlCommand comando = new SqlCommand(consulta, conexion);
          comando.Parameters.AddWithValue("@nombre", nombre);
          comando.Parameters.AddWithValue("@apellido", apellido);
          comando.Parameters.AddWithValue("@correo", correo);
          comando.Parameters.AddWithValue("@contrasena", contrasena);
          comando.Parameters.AddWithValue("@sexo", sexo);
          comando.Parameters.AddWithValue("@fechaNacimiento", fechaNacimiento.Value);
          comando.Parameters.AddWithValue("@telefono", telefono);
          comando.Parameters.AddWithValue("@idNacionalidad", idNacionalidad);

          int filas = comando.ExecuteNonQuery();

          if (filas > 0)
          {
            MessageBox.Show("Registro exitoso. ¡Bienvenido/a!", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            var loginWindow = new LoginWindow();
            this.Close();
            loginWindow.Show();
          }
          else
          {
            MessageBox.Show("No se pudo registrar el usuario.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show("Error al registrar: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }
  }
}



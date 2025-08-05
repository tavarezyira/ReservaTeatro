using System;
using System.Data.SqlClient;
using System.Windows;

namespace ReservaTeatro
{
  public partial class LoginWindow : Window
  {
    public LoginWindow()
    {
      InitializeComponent();
    }

    private void IniciarSesion_Click(object sender, RoutedEventArgs e)
    {
      string correo = txtCorreo.Text.Trim();
      string contrasena = txtContrasena.Password.Trim();

      if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
      {
        MessageBox.Show("Por favor, ingrese el correo y la contraseña.", "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
      }

      try
      {
        using (SqlConnection conexion = ConexionDB.ObtenerConexion())
        {
          conexion.Open();
          string consulta = @"SELECT Id, Nombre, EsAdmin 
                              FROM Usuarios 
                              WHERE Correo = @correo AND Contrasena = @contrasena";

          using (SqlCommand comando = new SqlCommand(consulta, conexion))
          {
            comando.Parameters.AddWithValue("@correo", correo);
            comando.Parameters.AddWithValue("@contrasena", contrasena);

            using (SqlDataReader reader = comando.ExecuteReader())
            {
              if (reader.Read())
              {
                int idUsuario = Convert.ToInt32(reader["Id"]);
                string nombreUsuario = reader["Nombre"].ToString();
                bool esAdmin = Convert.ToBoolean(reader["EsAdmin"]);

                MessageBox.Show($"¡Bienvenido, {nombreUsuario}!", "Ingreso exitoso", MessageBoxButton.OK, MessageBoxImage.Information);

                if (esAdmin)
                {
                  AdminWindow adminWindow = new AdminWindow();
                  adminWindow.Show();
                }
                else
                {
                  MainWindow main = new MainWindow(correo, idUsuario.ToString());
                  main.Show();
                }

                this.Close();
              }
              else
              {
                MessageBox.Show("Correo o contraseña incorrectos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show("Error al iniciar sesión: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    private void IrARegistro_Click(object sender, RoutedEventArgs e)
    {
      RegistroWindow registro = new RegistroWindow();
      this.Close();
      registro.Show();
    }
  }
}

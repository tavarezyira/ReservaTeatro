using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace ReservaTeatro
{
  public partial class AdminWindow : Window
  {
    private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=ReservaTeatroDB;Integrated Security=True";

    public AdminWindow()
    {
      InitializeComponent();
      CargarObras();
      CargarGeneros();
      CargarDirectores();
      CargarActores();
    }

    private void CargarObras()
    {
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlDataAdapter da = new SqlDataAdapter(@"
          SELECT o.Id, o.Titulo, o.Descripcion, g.Nombre AS Genero, d.Nombre AS Director
          FROM Obras o
          LEFT JOIN Genero g ON o.Id_genero = g.Id_genero
          LEFT JOIN Director d ON o.Id_director = d.Id_director", con);
        DataTable dt = new DataTable();
        da.Fill(dt);
        dgObras.ItemsSource = dt.DefaultView;
      }
    }

    private void CargarGeneros()
    {
      cbGenero.Items.Clear();
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Nombre FROM Genero", con);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cbGenero.Items.Add(reader["Nombre"].ToString());
        }
      }
    }

    private void CargarDirectores()
    {
      cbDirector.Items.Clear();
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Nombre FROM Director", con);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          cbDirector.Items.Add(reader["Nombre"].ToString());
        }
      }
    }

    private void AgregarDirector_Click(object sender, RoutedEventArgs e)
    {
      var ventana = new DirectorWindow();
      ventana.ShowDialog();
      CargarDirectores(); // Refresca lista luego de cerrar
    }

    private void CargarActores()
    {
      lbActores.Items.Clear();
      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT Nombre FROM Actor", con);
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
          lbActores.Items.Add(reader["Nombre"].ToString());
        }
      }
    }

    private void AgregarActor_Click(object sender, RoutedEventArgs e)
    {
      var ventana = new ActorWindow();
      ventana.ShowDialog();
      CargarActores(); // Refresca lista luego de cerrar
    }

    private int InsertarSiNoExiste(SqlConnection con, string tabla, string nombre)
    {
      string idColumna = tabla switch
      {
        "Genero" => "Id_genero",
        "Director" => "Id_director",
        "Actor" => "Id_actor",
        _ => throw new ArgumentException($"Tabla desconocida: {tabla}")
      };

      // Verificar si ya existe
      SqlCommand checkCmd = new SqlCommand($"SELECT {idColumna} FROM {tabla} WHERE Nombre = @Nombre", con);
      checkCmd.Parameters.AddWithValue("@Nombre", nombre);
      var result = checkCmd.ExecuteScalar();
      if (result != null)
        return Convert.ToInt32(result);

      // Insertar si no existe
      SqlCommand insertCmd = new SqlCommand($"INSERT INTO {tabla} (Nombre) OUTPUT INSERTED.{idColumna} VALUES (@Nombre)", con);
      insertCmd.Parameters.AddWithValue("@Nombre", nombre);
      return (int)insertCmd.ExecuteScalar();
    }

    private void btnAgregar_Click(object sender, RoutedEventArgs e)
    {
      string titulo = txtTitulo.Text;
      string descripcion = txtDescripcion.Text;
      string genero = cbGenero.Text;
      string director = cbDirector.Text;
      string duracion = txtDuracion.Text.Trim();

      if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(genero) || string.IsNullOrWhiteSpace(director))
      {
        MessageBox.Show("Completa todos los campos requeridos.");
        return;
      }

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();

        int generoId = InsertarSiNoExiste(con, "Genero", genero);
        int directorId = InsertarSiNoExiste(con, "Director", director);

        SqlCommand cmd = new SqlCommand(
          "INSERT INTO Obras (Titulo, Descripcion, Id_genero, Id_director, Duracion) OUTPUT INSERTED.Id " +
          "VALUES (@Titulo, @Descripcion, @GeneroId, @DirectorId, @duracion)", con);
        cmd.Parameters.AddWithValue("@Titulo", titulo);
        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
        cmd.Parameters.AddWithValue("@GeneroId", generoId);
        cmd.Parameters.AddWithValue("@DirectorId", directorId);
        cmd.Parameters.AddWithValue("@duracion", duracion);

        int obraId = (int)cmd.ExecuteScalar();

        foreach (string actor in lbActores.SelectedItems)
        {
          int actorId = InsertarSiNoExiste(con, "Actor", actor);
          SqlCommand linkCmd = new SqlCommand(
            "INSERT INTO obra_actor (Id_obra, Id_actor) VALUES (@ObraId, @ActorId)", con);
          linkCmd.Parameters.AddWithValue("@ObraId", obraId);
          linkCmd.Parameters.AddWithValue("@ActorId", actorId);
          linkCmd.ExecuteNonQuery();
        }

        MessageBox.Show("Obra agregada correctamente.");
        LimpiarCampos();
        CargarObras();
      }
    }

    private void btnEditar_Click(object sender, RoutedEventArgs e)
    {
      if (dgObras.SelectedItem == null)
      {
        MessageBox.Show("Selecciona una obra para editar.");
        return;
      }

      if (!int.TryParse(txtDuracion.Text, out int duracion))
      {
        MessageBox.Show("La duración debe ser un número entero válido.");
        return;
      }

      DataRowView row = (DataRowView)dgObras.SelectedItem;
      int obraId = Convert.ToInt32(row["Id"]);

      using (SqlConnection con = new SqlConnection(connectionString))
      {
        con.Open();
        int generoId = InsertarSiNoExiste(con, "Genero", cbGenero.Text);
        int directorId = InsertarSiNoExiste(con, "Director", cbDirector.Text);

        SqlCommand cmd = new SqlCommand("UPDATE Obras SET Titulo = @Titulo, Descripcion = @Descripcion, Id_genero = @GeneroId, Id_director = @DirectorId, Duracion = @Duracion WHERE Id = @Id", con);
        cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
        cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text);
        cmd.Parameters.AddWithValue("@GeneroId", generoId);
        cmd.Parameters.AddWithValue("@DirectorId", directorId);
        cmd.Parameters.AddWithValue("@Id", obraId);
        cmd.Parameters.AddWithValue("@Duracion", duracion);
        cmd.ExecuteNonQuery();

        SqlCommand delCmd = new SqlCommand("DELETE FROM obra_actor WHERE Id_obra = @ObraId", con);
        delCmd.Parameters.AddWithValue("@ObraId", obraId);
        delCmd.ExecuteNonQuery();

        foreach (string actor in lbActores.SelectedItems)
        {
          int actorId = InsertarSiNoExiste(con, "Actor", actor);
          SqlCommand insertCmd = new SqlCommand("INSERT INTO obra_actor (Id_obra, Id_actor) VALUES (@ObraId, @ActorId)", con);
          insertCmd.Parameters.AddWithValue("@ObraId", obraId);
          insertCmd.Parameters.AddWithValue("@ActorId", actorId);
          insertCmd.ExecuteNonQuery();
        }
      }

      MessageBox.Show("Obra actualizada.");
      LimpiarCampos();
      CargarObras();
    }

    private void btnEliminar_Click(object sender, RoutedEventArgs e)
    {
      if (dgObras.SelectedItem == null)
      {
        MessageBox.Show("Selecciona una obra para eliminar.");
        return;
      }

      DataRowView row = (DataRowView)dgObras.SelectedItem;
      int obraId = Convert.ToInt32(row["Id"]);

      var resultado = MessageBox.Show("¿Seguro que deseas eliminar esta obra?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
      if (resultado == MessageBoxResult.Yes)
      {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
          con.Open();

          SqlCommand cmdFunciones = new SqlCommand("DELETE FROM Funciones WHERE ObraID = @id", con);
          cmdFunciones.Parameters.AddWithValue("@id", obraId);
          cmdFunciones.ExecuteNonQuery();

          SqlCommand cmd1 = new SqlCommand("DELETE FROM obra_actor WHERE Id_obra = @Id", con);
          cmd1.Parameters.AddWithValue("@Id", obraId);
          cmd1.ExecuteNonQuery();

          SqlCommand cmd2 = new SqlCommand("DELETE FROM Obras WHERE Id = @Id", con);
          cmd2.Parameters.AddWithValue("@Id", obraId);
          cmd2.ExecuteNonQuery();
        }

        MessageBox.Show("Obra eliminada.");
        LimpiarCampos();
        CargarObras();
      }
    }

    private void dgObras_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (dgObras.SelectedItem is DataRowView row)
      {
        txtTitulo.Text = row["Titulo"].ToString();
        txtDescripcion.Text = row["Descripcion"].ToString();
        cbGenero.Text = row["Genero"].ToString();
        cbDirector.Text = row["Director"].ToString();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
          con.Open();
          SqlCommand cmd = new SqlCommand("SELECT a.Nombre FROM obra_actor oa INNER JOIN Actor a ON oa.Id_actor = a.Id_actor WHERE oa.Id_obra = @Id", con);
          cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(row["Id"]));
          SqlDataReader reader = cmd.ExecuteReader();

          lbActores.SelectedItems.Clear();
          while (reader.Read())
          {
            lbActores.SelectedItems.Add(reader["Nombre"].ToString());
          }
        }
      }
    }

    private void btnFunciones_Click(object sender, RoutedEventArgs e)
    {
      if (dgObras.SelectedItem == null)
      {
        MessageBox.Show("Selecciona una obra para gestionar sus funciones.");
        return;
      }

      DataRowView row = (DataRowView)dgObras.SelectedItem;
      int obraId = Convert.ToInt32(row["Id"]);

      FuncionesWindow funcionesWindow = new FuncionesWindow(obraId);
      funcionesWindow.ShowDialog();
    }

    private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
    {
      StartWindow start = new StartWindow();
      this.Close();
      start.Show();
    }

    private void LimpiarCampos()
    {
      txtTitulo.Clear();
      txtDescripcion.Clear();
      cbGenero.Text = "";
      cbDirector.Text = "";
      lbActores.SelectedItems.Clear();
      txtDuracion.Clear();
    }
  }
}

using System.Windows;

namespace ReservaTeatro
{
  public partial class MainWindow : Window
  {

    private string correoUsuario;
    private string codigoUsuario;

    public MainWindow()
    {
      InitializeComponent();
    }

    public MainWindow(string correo, string codigo) : this()
    {
      correoUsuario = correo;
      codigoUsuario = codigo;

    }

    private void btnReservar_Click(object sender, RoutedEventArgs e)
    {
      int idUsuario = int.Parse(codigoUsuario);
      string correo = correoUsuario;

      var ventanaReservar = new ReservarWindow(idUsuario, correo);
      ventanaReservar.ShowDialog();
    }

    private void btnConsultar_Click(object sender, RoutedEventArgs e)
    {
      int idUsuario = int.Parse(codigoUsuario);
      string correo = correoUsuario;

      this.Hide();
      ConsultarWindow ventana = new ConsultarWindow(idUsuario, correo);
      ventana.ShowDialog();
      this.Show();
    }

    private void btnSalir_Click(object sender, RoutedEventArgs e)
    {
      var ventanaInicio = new StartWindow();
      this.Close(); // Cierra el MainWindow actual
      ventanaInicio.Show();
    }
  }
}

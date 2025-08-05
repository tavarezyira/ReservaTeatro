using System.Windows;

namespace ReservaTeatro
{
  public partial class StartWindow : Window
  {
    public StartWindow()
    {
      InitializeComponent();
    }

    private void IniciarSesion_Click(object sender, RoutedEventArgs e)
    {
      var loginWindow = new LoginWindow();
      this.Close();
      loginWindow.Show();
      
    }

    private void Registrarse_Click(object sender, RoutedEventArgs e)
    {
      var registroWindow = new RegistroWindow();
      this.Close();
      registroWindow.Show();
    }
  }
}

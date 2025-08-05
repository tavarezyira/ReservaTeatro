using System;
using System.Data;
using System.Data.SqlClient;

public static class ConexionDB
{
  public static string cadena = "Server=DESKTOP-Q53T3GI\\SQLEXPRESS;Database=ReservaTeatroDB;Trusted_Connection=True;";

  public static SqlConnection ObtenerConexion()
  {
    return new SqlConnection(cadena);
  }
}


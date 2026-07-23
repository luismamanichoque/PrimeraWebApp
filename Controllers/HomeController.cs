using Microsoft.AspNetCore.Mvc;
using PrimeraWebApp.Models;
using System.Diagnostics;
using MySql.Data.MySqlClient;

namespace PrimeraWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            // 4. Bloque 'using' para asegurar que la conexión se cierre sola y no sature el servidor
            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                try
                {
                    conexion.Open(); // Intentamos abrir el canal físico

                    // Si funciona, guardamos un mensaje de éxito para la vista
                    ViewBag.MensajeConexion = "¡Conexión web exitosa a MySQL usando appsettings.json!";
                    ViewBag.EstiloConexion = "success"; // Clase verde de Bootstrap
                }
                catch (MySqlException ex)
                {
                    // Si falla (contraseña mala, servidor apagado), capturamos el error sin que se caiga la app
                    ViewBag.MensajeConexion = $"Error de conexión en el servidor: {ex.Message}";
                    ViewBag.EstiloConexion = "danger"; // Clase roja de Bootstrap
                }
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

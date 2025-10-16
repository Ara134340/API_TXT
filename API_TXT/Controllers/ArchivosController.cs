using Microsoft.AspNetCore.Mvc;

namespace API_TXT.Controllers
{

    [ApiController]
    [Route("archivos")]


    public class ArchivosController : Controller
    {
        [HttpPost("{nombreArchivo}")]
        public string Post(string nombreArchivo)
        {
            string carpeta = "DataFiles";



            Directory.CreateDirectory(carpeta);



            string ruta = Path.Combine(carpeta, $"{nombreArchivo}.txt");



            if (!System.IO.File.Exists(ruta))
            {
                System.IO.File.WriteAllText(ruta, "");
                return "Archivo Creado.";
            }
            return "El archivo ya existe.";
        }





        [HttpDelete("{nombreArchivo}")]
        public string Delete(string nombreArchivo)
        {
            string ruta = Path.Combine("DataFiles", $"{nombreArchivo}.txt");


            if (System.IO.File.Exists(ruta))
            {
                System.IO.File.Delete(ruta);
                return "Archivo Eliminado";
            }
            return "El archivo no existe.";
        }
    }
}

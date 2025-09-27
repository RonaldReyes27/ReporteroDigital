using System;

namespace ReporteroD {


    public class ServidorNoDisponibleException : Exception
    {
        public ServidorNoDisponibleException() : base("El servidor no está disponible.")
        {
        }
        public ServidorNoDisponibleException(string message) : base(message)
        {
        }
        public ServidorNoDisponibleException(string message, Exception inner) : base(message, inner)
        {
        }
    }

        public class Reportero {
            //Método para realizar un reporte
            //Evento que se dispara cuando se realiza un reporte
            public event Action<string> ReporteRealizado;

            //Evento que notifica el progreso de la descarga
            public event Action<string> ProgresoDescarga;

            public async Task<string> DownloadArticleTextAsync(bool falla = false) {


                // Simula progreso de descarga en 4 pasos de 25%
                for (int i = 1; i <= 4; i++)
                {
                    await Task.Delay(500); // Espera 0.5 segundos simulando tiempo de descarga
                    ProgresoDescarga?.Invoke($"Descargando texto... {i * 25}%");
                }

                // Simula fallo aleatorio según el parámetro 'falla'
                if (falla)
                    throw new ServidorNoDisponibleException("El servidor de artículos principal no responde.");

                // Retorna un texto de ejemplo si todo va bien
                return "El lanzamiento exitoso del telescopio ''Horizonte' ha marcado un hito en la observación de exoplanetas.\n" +
                       "Ingenieros de la NASA están probando nuevos sistemas de propulsión iónica para misiones a largo plazo. \n" +
                       "La impresión 3D de hábitats en la Luna y Marte se perfila como la solución clave para la colonización futura.\n" +
                       "Las agencias espaciales privadas están impulsando una era de turismo orbital y acceso comercial al espacio. \n" +
                       "La robótica avanzada es fundamental para la recolección de muestras y el análisis geológico en cuerpos celestes.";

            }
            // Método que simula la descarga de imágenes
            public async Task<List<string>> DownloadImageUrlsAsync()
            {
                // Simula progreso de descarga en 3 pasos de 33%
                for (int i = 1; i <= 3; i++)
                {
                    await Task.Delay(1000); // Espera 1 segundo por cada paso
                    ProgresoDescarga?.Invoke($"Descargando imágenes... {i * 33}%");
                }

                // Retorna una lista de URLs de imágenes de ejemplo
                return new List<string> { "foto1.jpg", "grafico.png", "imagen3.jpg" };
            }
            // Método que simula análisis de palabra clave
            public async Task<string> AnalyzeKeywordAsync(string articleText)
            {
                await Task.Delay(1500); // Simula trabajo de CPU
                return "NASA"; // Retorna una palabra clave de ejemplo
            }

            // Método para publicar el artículo
            // Llama al evento ReporteListo para notificar que el artículo está listo
            public void PublicarReporte(string titulo)
            {
                ReporteRealizado?.Invoke($"El reporte '{titulo}' está listo para publicar.");
            }

        }

    class program {

        static async Task Main(string[] args) {

            // Crear instancia de Reportero
            Reportero reportero = new Reportero();

            //Suscribirse a eventos
            // Evento para notificar cuando el reporte está listo
            reportero.ReporteRealizado += (mensaje) => Console.WriteLine(mensaje);
            // Evento para notificar el progreso de la descarga
            reportero.ProgresoDescarga += (progreso) => Console.WriteLine(progreso);

            try {

                Console.WriteLine( "Iniciando descarga de articulos e imagenes...\n");

                //Iniciar descargas en paralelo
                var tareaTexto = reportero.DownloadArticleTextAsync(falla: false); // Cambia a 'true' para simular fallo
                var tareaImagenes = reportero.DownloadImageUrlsAsync();

                // Espera a que ambas descargas terminen
                await Task.WhenAll(tareaTexto, tareaImagenes);

                // Obtener resultados
                string texto = tareaTexto.Result;
                List<string> imagenes = tareaImagenes.Result;

                // Analizar palabra clave (después de tener el texto)
                string keyword = await reportero.AnalyzeKeywordAsync(texto);


                // Mostrar artículo ensamblad
                Console.WriteLine("\n=== Artículo Final ===");
                Console.WriteLine("");
                Console.WriteLine($"Texto: {texto}");
                Console.WriteLine("");
                Console.WriteLine($"Palabra clave: {keyword}");
                Console.WriteLine("Imágenes: " + string.Join(", ", imagenes));


                // Notificar que el artículo está listo
                reportero.PublicarReporte("Tecnología Orbital");

            }
            catch (ServidorNoDisponibleException ex)
            {
                // Captura la excepción personalizada y muestra un mensaje amigable
                Console.WriteLine($"No se pudo completar el reporte. {ex.Message}");
            }



        }

    }

}
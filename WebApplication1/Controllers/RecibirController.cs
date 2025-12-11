using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("webhook")]
    public class RecibirController : ControllerBase
    {
        [HttpGet]
        public IActionResult Webhook(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.challenge")] string challenge,
            [FromQuery(Name = "hub.verify_token")] string verify_token
        )
        {
            const string VERIFY_TOKEN = "holaa"; // tu token en Meta debe ser exactamente este

            if (mode == "subscribe" && verify_token == VERIFY_TOKEN)
            {
                // Meta exige responder solo el challenge como texto plano
                return Content(challenge, "text/plain");
            }

            return Unauthorized();
        }

        [HttpPost]
        public IActionResult Datos([FromBody] WebHookResponseModel entry)
        {
            var mensaje = entry.entry[0].changes[0].value.messages[0];

            string texto;

            // Si es mensaje de texto normal
            if (mensaje.type == "text" && mensaje.text != null)
            {
                texto = $"mensaje_recibido={mensaje.text.body}{Environment.NewLine}" +
                        $"id_wa={mensaje.id}{Environment.NewLine}" +
                        $"telefono_wa={mensaje.from}{Environment.NewLine}";
            }
            // Si es mensaje de botón
            else if (mensaje.type == "button" && mensaje.button != null)
            {
                texto = $"mensaje_recibido={mensaje.button.text}{Environment.NewLine}" +
                        $"id_wa={mensaje.id}{Environment.NewLine}" +
                        $"telefono_wa={mensaje.from}{Environment.NewLine}";
            }
            else
            {
                texto = $"tipo={mensaje.type}{Environment.NewLine}" +
                        $"id_wa={mensaje.id}{Environment.NewLine}" +
                        $"telefono_wa={mensaje.from}{Environment.NewLine}" +
                        $"detalle=mensaje sin campo text/button";
            }

            System.IO.File.WriteAllText("texto.txt", texto);

            var ultimoEvento = new
            {
                from = mensaje.from,
                accion = mensaje.button?.payload,
                textoRecibido = mensaje.text?.body ?? mensaje.button?.text
            };

            System.IO.File.WriteAllText("ultimo_evento.json",
                JsonSerializer.Serialize(ultimoEvento));

            // Siempre responde 200 OK para que WhatsApp no marque error
            return Ok(new { status = "recibido" });
        }

        [HttpGet("ultimo")]
        public IActionResult ObtenerUltimoEvento()
        {
            if (!System.IO.File.Exists("ultimo_evento.json"))
                return NotFound();

            var json = System.IO.File.ReadAllText("ultimo_evento.json");
            return Content(json, "application/json");
        }

    }
}

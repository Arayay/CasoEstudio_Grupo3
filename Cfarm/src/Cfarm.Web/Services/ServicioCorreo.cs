using System.Net;
using System.Net.Mail;

namespace Cfarm.Web.Services;

public interface IServicioCorreo
{
    /// <summary>Envía el correo y devuelve la ruta del archivo cuando se guarda en disco (modo demostración).</summary>
    Task<string?> EnviarAsync(string para, string asunto, string html);
}

/// <summary>
/// Envío de correos (GDU-005). Si la sección "Smtp" de appsettings.json tiene servidor, envía por SMTP;
/// si no, guarda el correo como .html en App_Data/Correos para poder abrir el enlace durante la demostración.
/// </summary>
public sealed class ServicioCorreo(IConfiguration config, IWebHostEnvironment entorno, ILogger<ServicioCorreo> log) : IServicioCorreo
{
    public async Task<string?> EnviarAsync(string para, string asunto, string html)
    {
        var smtp = config.GetSection("Smtp");
        var servidor = smtp["Servidor"];
        if (!string.IsNullOrWhiteSpace(servidor))
        {
            using var cliente = new SmtpClient(servidor, smtp.GetValue("Puerto", 587))
            {
                EnableSsl = smtp.GetValue("Ssl", true),
                Credentials = new NetworkCredential(smtp["Usuario"], smtp["Clave"])
            };
            using var mensaje = new MailMessage(smtp["Remitente"] ?? "no-responder@cfarm.demo", para, asunto, html) { IsBodyHtml = true };
            await cliente.SendMailAsync(mensaje);
            return null;
        }

        var carpeta = Path.Combine(entorno.ContentRootPath, "App_Data", "Correos");
        Directory.CreateDirectory(carpeta);
        var archivo = Path.Combine(carpeta, $"{DateTime.Now:yyyyMMdd-HHmmss}-{para.Replace('@', '_')}.html");
        await File.WriteAllTextAsync(archivo,
            $"<!DOCTYPE html><meta charset=\"utf-8\"><p><b>Para:</b> {WebUtility.HtmlEncode(para)}<br><b>Asunto:</b> {WebUtility.HtmlEncode(asunto)}</p><hr>{html}");
        log.LogInformation("Correo guardado en {Archivo}", archivo);
        return archivo;
    }
}

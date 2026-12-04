using System.Net;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cfarm.Web.Infrastructure;

public static class HtmlExtensions
{
    /// <summary>Icono SVG del sprite definido en Views/Shared/_Iconos.cshtml (DN01 4.5.2, Iconografía).</summary>
    public static IHtmlContent Icono(this IHtmlHelper html, string nombre, int tam = 20) =>
        new HtmlString(
            $"<svg class=\"icono\" width=\"{tam}\" height=\"{tam}\" aria-hidden=\"true\" focusable=\"false\"><use href=\"#i-{nombre}\"></use></svg>");

    /// <summary>Etiqueta de estado. El color siempre acompaña al texto, nunca lo sustituye.</summary>
    public static IHtmlContent Estado(this IHtmlHelper html, string estado) =>
        new HtmlString($"<span class=\"badge badge-{ClaseEstado(estado)}\">{WebUtility.HtmlEncode(estado)}</span>");

    private static string ClaseEstado(string estado) => estado switch
    {
        "Activo" or "Activa" or "Aceptada" or "Pagada" or "Completado" or "Entregada" or "Validada"
            or "Exitosa" or "Conectado" or "Finalizado" or "Listo para venta" or "Confirmada"
            or "Recibida" or "Liquidada" or "Resuelto" or "Encendida" or "En rango" => "ok",

        "Pendiente" or "Procesando" or "Parcial" or "En proceso" or "Preparación" or "En ruta"
            or "Programada" or "Listo para retiro" or "Con advertencias" or "Abierta" or "Enviada"
            or "Por liquidar" or "Crecimiento" or "Enraizamiento" or "Plantado" or "Reprogramada"
            or "Por vencer" or "Pendiente de aprobación" or "Sin responsable" or "Listo para despacho" or "Responsable asignado" or "Vence hoy" => "aviso",

        "Rechazada" or "Cancelado" or "Cancelada" or "Inactivo" or "Inactiva" or "Fallida"
            or "No validada" or "Desconectado" or "Anulada" or "No entregada" or "Sin resolver"
            or "Fuera de rango" or "Vencida" or "Bloqueado" or "Atrasado" or "DELETE" or "BLOQUEO" => "error",

        "INSERT" => "ok",
        "UPDATE" => "aviso",

        _ => "neutro"
    };
}

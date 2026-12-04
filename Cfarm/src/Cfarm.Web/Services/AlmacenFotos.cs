using System.Buffers.Binary;

namespace Cfarm.Web.Services;

/// <summary>
/// Fotografía del usuario (GDU-001/002): valida FORMATO (JPG o PNG por su contenido, no por la extensión),
/// TAMAÑO (máximo 2 MB) y RESOLUCION (entre 100×100 y 4000×4000 px) y la guarda en wwwroot/uploads/usuarios.
/// </summary>
public sealed class AlmacenFotos(IWebHostEnvironment entorno)
{
    public const long TamanoMaximo = 2 * 1024 * 1024;
    public const int LadoMinimo = 100, LadoMaximo = 4000;
    public const string Regla = "JPG o PNG, máximo 2 MB, entre 100×100 y 4000×4000 píxeles.";

    public async Task<(string? Ruta, string? Error)> GuardarAsync(IFormFile archivo)
    {
        if (archivo.Length == 0) return (null, "El archivo está vacío.");
        if (archivo.Length > TamanoMaximo) return (null, "La fotografía supera los 2 MB.");

        using var memoria = new MemoryStream();
        await archivo.CopyToAsync(memoria);
        var bytes = memoria.ToArray();

        var (formato, ancho, alto) = Leer(bytes);
        if (formato is null) return (null, "Formato no permitido. Use JPG o PNG.");
        if (ancho < LadoMinimo || alto < LadoMinimo || ancho > LadoMaximo || alto > LadoMaximo)
            return (null, $"Resolución no permitida ({ancho}×{alto}). Debe estar entre 100×100 y 4000×4000 píxeles.");

        var carpeta = Path.Combine(entorno.WebRootPath, "uploads", "usuarios");
        Directory.CreateDirectory(carpeta);
        var nombre = $"{Guid.NewGuid():N}.{formato}";
        await File.WriteAllBytesAsync(Path.Combine(carpeta, nombre), bytes);
        return ($"/uploads/usuarios/{nombre}", null);
    }

    private static (string? Formato, int Ancho, int Alto) Leer(byte[] b)
    {
        // PNG: firma de 8 bytes y luego el bloque IHDR con ancho y alto.
        if (b.Length > 24 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47)
            return ("png", BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(16)), BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(20)));

        // JPEG: FF D8 y se recorren los segmentos hasta el marcador SOF con las dimensiones.
        if (b.Length > 4 && b[0] == 0xFF && b[1] == 0xD8)
        {
            var i = 2;
            while (i + 9 < b.Length)
            {
                if (b[i] != 0xFF) { i++; continue; }
                var marcador = b[i + 1];
                if (marcador is >= 0xC0 and <= 0xCF && marcador is not (0xC4 or 0xC8 or 0xCC))
                    return ("jpg", BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(i + 7)), BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(i + 5)));
                if (marcador is 0xD8 or 0x01 or (>= 0xD0 and <= 0xD7)) { i += 2; continue; }
                i += 2 + BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(i + 2));
            }
        }
        return (null, 0, 0);
    }
}

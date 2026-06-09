using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using InffoEventos.Data;    


namespace InffoEventos.Helpers
{
    public static class SlugHelper
    {
        
        public static string GenerarSlug(string texto)
        {
            texto = texto.ToLower().Trim();

            // quitar acentos
            var normalized = texto.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                var unicode = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicode != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            texto = builder.ToString().Normalize(NormalizationForm.FormC);

            // reemplazar espacios por -
            texto = Regex.Replace(texto, @"\s+", "-");

            // eliminar caracteres no válidos
            texto = Regex.Replace(texto, @"[^a-z0-9\-]", "");

            // eliminar guiones duplicados
            texto = Regex.Replace(texto, @"-+", "-");

            return texto.Trim('-');
        }
     

     public static async Task<string> GenerarSlugUnico(
                string nombre,
                AppDbContext context)
            {
                var slugBase = GenerarSlug(nombre);

                var slugs = await context.Evento
                    .Where(e => e.slug.StartsWith(slugBase))
                    .Select(e => e.slug)
                    .ToListAsync();

                if (!slugs.Contains(slugBase))
                    return slugBase;

                int contador = 1;
                string nuevoSlug;

                do
                {
                    nuevoSlug = $"{slugBase}-{contador}";
                    contador++;
                }
                while (slugs.Contains(nuevoSlug));

                return nuevoSlug;
            }
    }
}
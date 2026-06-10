using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace InffoEventos.Helpers
{
    public static class SlugHelper
    {
        public static string GenerarSlug(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            // minúsculas
            texto = texto.ToLowerInvariant().Trim();

            // quitar acentos
            var normalized = texto.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            texto = builder.ToString().Normalize(NormalizationForm.FormC);

            // reemplazar caracteres especiales por espacios
            texto = Regex.Replace(texto, @"[^a-z0-9]", " ");

            // espacios múltiples → un solo guion
            texto = Regex.Replace(texto, @"\s+", "-");

            // guiones múltiples → un solo guion
            texto = Regex.Replace(texto, @"-+", "-");

            // eliminar guiones al inicio y fin
            return texto.Trim('-');
        }
    }
}
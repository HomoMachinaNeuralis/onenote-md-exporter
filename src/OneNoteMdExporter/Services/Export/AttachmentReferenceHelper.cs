using System.Text.RegularExpressions;

namespace alxnbl.OneNoteMdExporter.Services.Export
{
    /// <summary>
    /// COM-free, pure string logic for normalizing file names. Kept out of <see cref="ExportServiceBase"/> so it can be
    /// unit-tested without the COM-coupled base class (OneNote interop).
    /// </summary>
    internal static class AttachmentReferenceHelper
    {
        /// <summary>
        /// Normalize OneNote file names for comparison: replace no-break/narrow spaces (U+00A0/2007/202F) with a
        /// normal space and strip invisible formatting characters (soft hyphen, zero-width spaces, word joiner, BOM).
        /// OneNote keeps these in a file name but PanDoc strips/normalizes them in the &lt;&lt;name&gt;&gt; tag, which
        /// would otherwise make the attachment file name and the markdown link differ by an (invisible) character and
        /// break the link.
        /// </summary>
        internal static string RemoveInvisibleChars(string s)
        {
            if (s == null) return null;
            s = Regex.Replace(s, "[\u00A0\u2007\u202F]", " ");
            return Regex.Replace(s, "[\u00AD\u200B\u200C\u200D\u2060\uFEFF]", "");
        }
    }
}

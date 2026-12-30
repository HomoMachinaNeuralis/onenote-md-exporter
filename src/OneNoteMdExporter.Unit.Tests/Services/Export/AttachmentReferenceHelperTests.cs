using alxnbl.OneNoteMdExporter.Services.Export;
using NUnit.Framework;

namespace OneNoteMdExporter.Unit.Tests.Services.Export
{
    /// <summary>
    /// Unit tests for the COM-free attachment reference logic (Obsidian-safe markdown links + file-name
    /// normalization). Uses only synthetic file names (no PII / no real attachment names).
    /// </summary>
    [TestFixture]
    public class AttachmentReferenceHelperTests
    {
        // ---- RemoveInvisibleChars ----

        [Test]
        public void RemoveInvisibleChars_NoBreakSpace_BecomesNormalSpace()
        {
            var input = "a" + (char)0x00A0 + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("a b"));
        }

        [Test]
        public void RemoveInvisibleChars_NarrowNoBreakSpace_BecomesNormalSpace()
        {
            var input = "a" + (char)0x202F + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("a b"));
        }

        [Test]
        public void RemoveInvisibleChars_FigureSpace_BecomesNormalSpace()
        {
            var input = "a" + (char)0x2007 + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("a b"));
        }

        [Test]
        public void RemoveInvisibleChars_SoftHyphen_IsStripped()
        {
            var input = "a" + (char)0x00AD + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("ab"));
        }

        [Test]
        public void RemoveInvisibleChars_ZeroWidthSpace_IsStripped()
        {
            var input = "a" + (char)0x200B + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("ab"));
        }

        [Test]
        public void RemoveInvisibleChars_ByteOrderMark_IsStripped()
        {
            var input = "a" + (char)0xFEFF + "b";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("ab"));
        }

        [Test]
        public void RemoveInvisibleChars_PlainName_Unchanged()
        {
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars("Rechnung 2024.pdf"), Is.EqualTo("Rechnung 2024.pdf"));
        }

        [Test]
        public void RemoveInvisibleChars_Null_ReturnsNull()
        {
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(null), Is.Null);
        }

        [Test]
        public void RemoveInvisibleChars_EmptyString_ReturnsEmptyString()
        {
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(""), Is.Empty);
        }

        [Test]
        public void RemoveInvisibleChars_NoBreakSpaceAndSoftHyphenCombined_BothNormalized()
        {
            var input = "a" + (char)0x00A0 + "b" + (char)0x00AD + "c";
            Assert.That(AttachmentReferenceHelper.RemoveInvisibleChars(input), Is.EqualTo("a bc"));
        }
    }
}

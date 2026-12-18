using System;
using System.Security.Cryptography;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class ReceiptKeyTests
    {
        [Test]
        public void ReadsAPlayKeyEvenWithLineBreaks()
        {
            using (var rsa = RSA.Create(2048))
            {
                var der = rsa.ExportSubjectPublicKeyInfo();
                var base64 = Convert.ToBase64String(der);
                var pasted = " " + base64.Substring(0, 60) + "\r\n" + base64.Substring(60) + "\n";
                Assert.That(ReceiptKey.Parse(base64), Is.EqualTo(der));
                Assert.That(ReceiptKey.Parse(pasted), Is.EqualTo(der), "a key pasted over several lines still reads");
            }
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("not a key!")]
        [TestCase("aGVsbG8=")]
        public void RefusesWhatIsNotAKey(string text) => Assert.That(ReceiptKey.Parse(text), Is.Null);
    }
}

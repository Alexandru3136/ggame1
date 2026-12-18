using System;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The Google Play license key that Android purchases are checked against: the base64 public key
    /// from Play Console (Monetize → Monetization setup), set as the GOOGLE_PLAY_PUBLIC_KEY variable.
    /// Apple needs none: StoreKit 2 checks its own transactions.
    /// </summary>
    public static class ReceiptKey
    {
        /// <summary>The key's bytes, or null when the text is empty or not a key: blanks and line breaks from a paste are dropped.</summary>
        public static byte[] Parse(string base64)
        {
            var text = new string((base64 ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray());
            if (text.Length == 0) return null;
            try
            {
                var key = Convert.FromBase64String(text);
                // An RSA public key in X.509 form starts with a DER sequence and is a few hundred bytes long.
                return key.Length >= 128 && key[0] == 0x30 ? key : null;
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}

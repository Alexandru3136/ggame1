#if UNITY_IAP
using UnityEngine.Purchasing;
#if UNITY_ANDROID
using System;
using CatConveyor.Core;
using UnityEngine;
using UnityEngine.Purchasing.Security;
#endif

namespace CatConveyor.Billing
{
    /// <summary>
    /// Checks a new Android order's receipt against the Google Play license key that the build wrote
    /// into Resources/receipt_key.json (<see cref="CatConveyor.Core.ReceiptKey"/>), with Unity IAP's
    /// CrossPlatformValidator: the signature and the app id must match, so a patched billing app cannot
    /// hand out products. Only Android builds compile the validator: on iOS every order passes, since
    /// StoreKit 2 checks Apple's transactions itself. A build with no key (a test build) passes every
    /// order and says so once.
    /// </summary>
    internal sealed class ReceiptCheck
    {
#if UNITY_ANDROID
        private readonly CrossPlatformValidator validator;

        public ReceiptCheck()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            var file = Resources.Load<TextAsset>("receipt_key");
            var key = file == null ? null : ReceiptKey.Parse(JsonUtility.FromJson<KeyFile>(file.text)?.googlePlayKey);
            if (key == null)
            {
                Debug.LogWarning("Billing: no Google Play license key in this build; purchases are not checked.");
                return;
            }
            validator = new CrossPlatformValidator(key, Application.identifier);
        }

        /// <summary>
        /// True when a pending order's receipt is signed by Google Play for this app, or when there is
        /// nothing to check it with. Confirmed orders carry no receipt, so only pending ones are checked.
        /// </summary>
        public bool Genuine(Order order)
        {
            if (validator == null) return true;
            try
            {
                validator.Validate(order.Info.Receipt);
                return true;
            }
            catch (IAPSecurityException e)
            {
                Debug.LogWarning($"Billing: an order's receipt failed the check ({e.GetType().Name}); it is not given.");
                return false;
            }
            catch (Exception e)
            {
                // Not confirmed, Google Play refunds it after three days; the error reaches the crash reports.
                Debug.LogError($"Billing: an order's receipt could not be checked: {e.Message}");
                return false;
            }
        }

        // The JSON's shape, as CatConveyor.EditorTools.CiReceipts writes it.
        private sealed class KeyFile
        {
            public string googlePlayKey;
        }
#else
        public bool Genuine(Order order) => true;
#endif
    }
}
#endif

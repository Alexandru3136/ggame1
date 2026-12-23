using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>Marks a crate's collider with its column, so a tap can find it.</summary>
    public sealed class CrateColumn : MonoBehaviour
    {
        public int Column;
    }
}

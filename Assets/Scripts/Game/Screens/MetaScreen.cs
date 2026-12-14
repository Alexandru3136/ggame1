using UnityEngine.UIElements;

namespace CatConveyor.Game
{
    /// <summary>
    /// A screen over the game, built once and shown by <see cref="ScreenHost"/>: it pauses the
    /// level while it is open and closes itself, by its close button or its last choice.
    /// </summary>
    public abstract class MetaScreen
    {
        /// <summary>The screen's element, built on first use.</summary>
        public VisualElement Root => root ?? (root = Build());

        public bool IsOpen { get; private set; }

        private VisualElement root;

        /// <summary>Called each time the screen opens, after its element exists.</summary>
        public void Open()
        {
            IsOpen = true;
            Refresh();
        }

        /// <summary>Builds the screen again, in place if it is shown: after the language changed.</summary>
        public void Rebuild()
        {
            if (root == null) return;
            var old = root;
            root = Build();
            if (old.parent != null) old.parent.Insert(old.parent.IndexOf(old), root);
            old.RemoveFromHierarchy();
            if (IsOpen) Refresh();
        }

        /// <summary>The Android back button: closes the screen, unless the screen answers it otherwise.</summary>
        public virtual void Back() => Close();

        protected void Close() => IsOpen = false;

        protected abstract VisualElement Build();

        /// <summary>Brings the screen in line with the game's state.</summary>
        protected virtual void Refresh()
        {
        }
    }
}

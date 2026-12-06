using System;
using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// The collection: pick a color, then an owned breed to print on it. Breeds not owned yet show
    /// only their rarity, so the player sees what capsules can still bring.
    /// </summary>
    public sealed class CollectionScreen
    {
        private const int Columns = 4;

        private Coat selected = Coat.Red;
        private Vector2 scroll;
        private GUIStyle cell;

        /// <summary>Raised after a breed was equipped.</summary>
        public event Action Equipped;

        /// <summary>Draws the screen; returns false when the player closed it.</summary>
        public bool Draw(Collection collection, FaceSprites faces)
        {
            if (!ScreenFrame.Draw($"Colecție · {collection.Owned.Count}/{Breeds.All.Count}")) return false;
            var u = ScreenFrame.Unit;
            var w = Screen.width;
            float gap = 8 * u, x = 16 * u, chip = (w - 2 * x - 4 * gap) / 5;
            var y = 56 * u;
            foreach (var coat in Collection.AllCoats)
            {
                var rect = new Rect(x + (int)coat * (chip + gap), y, chip, chip);
                GUI.backgroundColor = Palette.Of(coat);
                if (GUI.Button(rect, faces.Texture(collection.EquippedOn(coat)))) selected = coat;
                GUI.backgroundColor = Color.white;
                if (coat == selected) GUI.Box(new Rect(rect.x, rect.yMax + 2 * u, rect.width, 6 * u), "");
            }
            y += chip + 14 * u;
            GUI.Label(new Rect(x, y, w - 2 * x, 30 * u), $"{BreedText.Color(selected)}: {BreedText.Name(collection.EquippedOn(selected))} · atinge o pisică");
            y += 36 * u;

            if (cell == null) cell = new GUIStyle(GUI.skin.button) { imagePosition = ImagePosition.ImageAbove, wordWrap = true };
            cell.fontSize = Mathf.RoundToInt(14 * u);
            var inner = w - 2 * x - 20 * u; // Room for the vertical scrollbar.
            float cw = (inner - (Columns - 1) * gap) / Columns, ch = cw + 40 * u;
            var rows = (Breeds.All.Count + Columns - 1) / Columns;
            var view = new Rect(0, 0, inner, rows * (ch + gap));
            scroll = GUI.BeginScrollView(new Rect(x, y, w - 2 * x, Screen.height - y - 8 * u), scroll, view);
            for (var i = 0; i < Breeds.All.Count; i++)
                DrawBreed(Breeds.All[i], new Rect(i % Columns * (cw + gap), i / Columns * (ch + gap), cw, ch), collection, faces);
            GUI.EndScrollView();
            return true;
        }

        private void DrawBreed(Breed breed, Rect rect, Collection collection, FaceSprites faces)
        {
            var rarity = BreedText.Rarity(breed.Rarity);
            if (!collection.Owns(breed.Id))
            {
                GUI.enabled = false;
                GUI.Button(rect, $"?\n{rarity}", cell);
                GUI.enabled = true;
                return;
            }
            var on = collection.EquippedOn(selected) == breed.Id ? "● " : ""; // A glyph the default font has.
            if (GUI.Button(rect, new GUIContent($"{on}{BreedText.Name(breed.Id)}\n{rarity}", faces.Texture(breed.Id)), cell)
                && collection.Equip(selected, breed.Id))
                Equipped?.Invoke();
        }
    }
}

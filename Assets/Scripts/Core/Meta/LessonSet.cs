using System;
using System.Collections;
using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>
    /// The tutorials a player has learned, saved with the profile. <see cref="Learned"/> fires once per lesson,
    /// when it is first added, whoever adds it (a card, a HUD arrow or a booster's free use), so analytics can
    /// count how far new players get.
    /// </summary>
    public sealed class LessonSet : ICollection<Tutorial>
    {
        private readonly HashSet<Tutorial> lessons;

        public LessonSet(IEnumerable<Tutorial> learned = null) =>
            lessons = new HashSet<Tutorial>(learned ?? Array.Empty<Tutorial>());

        /// <summary>A lesson learned for the first time.</summary>
        public event Action<Tutorial> Learned;

        public int Count => lessons.Count;
        public bool IsReadOnly => false;

        /// <summary>Adds the lesson; true, and <see cref="Learned"/>, only the first time.</summary>
        public bool Add(Tutorial lesson)
        {
            if (!lessons.Add(lesson)) return false;
            Learned?.Invoke(lesson);
            return true;
        }

        void ICollection<Tutorial>.Add(Tutorial lesson) => Add(lesson);
        public bool Contains(Tutorial lesson) => lessons.Contains(lesson);
        public bool Remove(Tutorial lesson) => lessons.Remove(lesson);
        public void Clear() => lessons.Clear();
        public void CopyTo(Tutorial[] array, int index) => lessons.CopyTo(array, index);
        public IEnumerator<Tutorial> GetEnumerator() => lessons.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}

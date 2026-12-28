namespace CatConveyor.Core
{
    /// <summary>Twin crates (<see cref="Crate.Twin"/>): opening one at the front opens the other, wherever it is.</summary>
    public sealed partial class GameSession
    {
        /// <summary>
        /// Where the twin of a column's front crate is, its column and its index back to front, which a tap on the
        /// column opens too; (-1, -1) for none.
        /// </summary>
        public (int Column, int Index) TwinAt(int column) => FrontCrate(column) is Crate front ? TwinOf(front) : (-1, -1);

        // The other crate of a front crate's twin pair, and where it is; (-1, -1) for none.
        private (int Column, int Index) TwinOf(Crate front)
        {
            if (front.Twin == 0) return (-1, -1);
            for (var c = 0; c < crates.Count; c++)
                for (var k = 0; k < crates[c].Count; k++)
                    if (crates[c][k] != front && crates[c][k].Twin == front.Twin) return (c, k);
            return (-1, -1);
        }

        // The twin of a crate just opened opens too: at the front as a tied one does, behind it pulled out of its
        // column, its cats following the first one's into the funnel.
        private void OpenTwin(int column, int index)
        {
            var twin = crates[column][index];
            if (index == crates[column].Count - 1)
            {
                Open(column, twin, true);
                return;
            }
            crates[column].RemoveAt(index);
            for (var i = 0; i < Crate.CatCount; i++) pending.Add(new Cat(nextCatId++, twin.Coat));
            events.Add(new GameEvent(GameEventType.CrateOpened, column, special: true));
            Reveal(column);
        }
    }
}

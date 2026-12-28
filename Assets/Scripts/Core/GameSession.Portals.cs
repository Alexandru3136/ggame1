namespace CatConveyor.Core
{
    /// <summary>Portal crates (<see cref="CrateSpec.Portal"/>): opening one at the front opens the front crate of the column it points to.</summary>
    public sealed partial class GameSession
    {
        /// <summary>
        /// The column whose front crate a tap on this column opens too, through the portal on this column's front crate; -1
        /// for none. A column with no crate, or a front crate tied, a twin or a portal itself, takes nothing through it.
        /// </summary>
        public int PortalAt(int column)
        {
            var front = FrontCrate(column);
            if (front == null || front.Portal == 0) return -1;
            var end = PortalEnd(front.Portal - 1);
            var target = end < 0 ? null : FrontCrate(end);
            return target == null || target.Tie != null || target.Twin > 0 || target.Portal > 0 ? -1 : end;
        }

        // The crate a portal points to opens whatever holds it shut: sleep, a padlock, ice, glass or a lit fuse.
        private void OpenPortal(int column, Crate target)
        {
            target.Sleepy = target.Frozen = target.Glass = false;
            target.Lock = target.Fuse = 0;
            burnt.Remove(target);
            Open(column, target, true);
        }
    }
}

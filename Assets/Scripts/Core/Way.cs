namespace CatConveyor.Core
{
    /// <summary>
    /// The side of a place an arrow points to (<see cref="CrateSpec.Way"/>): <see cref="Front"/> toward the funnel,
    /// <see cref="Left"/> to the column before its own and <see cref="Right"/> to the next one, as they are numbered.
    /// </summary>
    public enum Way { None, Front, Back, Left, Right }
}

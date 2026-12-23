using System.IO;
using CatConveyor.Core;

/// <summary>Writes the store pictures' cat faces as raw RGBA files, rows top to bottom, into the folder given.</summary>
internal static class Program
{
    private const int IconFace = 737, BeltFace = 400; // The icon's face is 72% of 1024, as in CiBranding.

    private static readonly (string Breed, Accessory Worn)[] Belt =
    {
        ("ragdoll", Accessory.Glasses), ("ginger", Accessory.None), ("white", Accessory.Crown), ("calico", Accessory.Bow),
        ("tuxedo", Accessory.PartyHat), ("maneki", Accessory.Flower), ("siamese", Accessory.BowTie), ("black", Accessory.None),
    };

    private static void Main(string[] args)
    {
        Directory.CreateDirectory(args[0]);
        Write(args[0], "icon", FaceArt.Pixels(Breeds.Get("ginger"), IconFace));
        foreach (var (breed, worn) in Belt) Write(args[0], breed, FaceArt.Pixels(Breeds.Get(breed), BeltFace, Mood.Normal, worn));
    }

    private static void Write(string folder, string name, uint[] pixels)
    {
        var bytes = new byte[pixels.Length * 4];
        for (var i = 0; i < bytes.Length; i++) bytes[i] = (byte)(pixels[i / 4] >> (24 - i % 4 * 8));
        File.WriteAllBytes(Path.Combine(folder, name + ".rgba"), bytes);
    }
}

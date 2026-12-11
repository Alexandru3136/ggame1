using System.IO;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class SaveFilesTests
    {
        private string folder;
        private SaveFiles files;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "catconveyor-save-" + Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            files = new SaveFiles(folder);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(folder, true);

        private static SaveData AtLevel(int level) => new SaveData { Level = level };

        [Test]
        public void NoFilesIsANewPlayer()
        {
            var (save, from) = files.Load();
            Assert.That(from, Is.EqualTo(SaveSource.None));
            Assert.That(save.Level, Is.EqualTo(1));
        }

        [Test]
        public void AWriteKeepsTheSaveBeforeItAsTheBackup()
        {
            files.Write(AtLevel(5));
            Assert.That(File.Exists(files.Backup), Is.False);
            files.Write(AtLevel(6));
            Assert.That(SaveJson.Read(File.ReadAllText(files.Backup)).Level, Is.EqualTo(5));
            Assert.That(File.Exists(files.Temp), Is.False);
            var (save, from) = files.Load();
            Assert.That((save.Level, from), Is.EqualTo((6, SaveSource.Main)));
        }

        [TestCase("")]
        [TestCase("{\"level\": 7, \"coi")]
        public void AnUnreadableSaveFallsBackToTheBackup(string broken)
        {
            files.Write(AtLevel(5));
            files.Write(AtLevel(6));
            File.WriteAllText(files.Main, broken);
            var (save, from) = files.Load();
            Assert.That((save.Level, from), Is.EqualTo((5, SaveSource.Backup)));
            Assert.That(Directory.GetFiles(folder, "save.unreadable-*.json"), Has.Length.EqualTo(1));
        }

        [Test]
        public void TheBackupSurvivesTheWriteAfterARestore()
        {
            files.Write(AtLevel(5));
            files.Write(AtLevel(6));
            File.WriteAllText(files.Main, "");
            var (restored, _) = files.Load();
            files.Write(restored); // The game saves soon after starting.
            File.WriteAllText(files.Main, ""); // Broken again.
            var (save, from) = files.Load();
            Assert.That((save.Level, from), Is.EqualTo((5, SaveSource.Backup)));
        }

        [Test]
        public void AWriteCutShortIsUsedWhenNothingElseReads()
        {
            files.Write(AtLevel(5));
            File.WriteAllText(files.Main, "");
            File.WriteAllText(files.Temp, SaveJson.Write(AtLevel(8)));
            var (save, from) = files.Load();
            Assert.That((save.Level, from), Is.EqualTo((8, SaveSource.Unfinished)));
        }

        [Test]
        public void NothingReadableIsLostProgress()
        {
            File.WriteAllText(files.Main, "not json");
            File.WriteAllText(files.Backup, "");
            var (save, from) = files.Load();
            Assert.That((save.Level, from), Is.EqualTo((1, SaveSource.Lost)));
            Assert.That(SaveText.Restored(from), Is.Not.Null);
        }

        [Test]
        public void OnlyARestoredOrLostSaveIsToldToThePlayer()
        {
            Assert.That(SaveText.Restored(SaveSource.Main), Is.Null);
            Assert.That(SaveText.Restored(SaveSource.None), Is.Null);
            Assert.That(SaveText.Restored(SaveSource.Backup), Is.Not.Null);
        }
    }
}

using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace LiteGL.Data.Tests
{
    [TestClass()]
    public class FbProfileTests
    {
        [TestMethod()]
        public void LoadFromFileTest()
        {
            string path = @"test.txt";
            ObservableCollection<Profile> profilies = Fb.Profile.LoadFromFile(path);

            Assert.AreEqual(12, profilies.Count);

            profilies = Fb.Profile.LoadFromFile(path, true);
            Assert.AreEqual(12, profilies.Count);

            try
            {
                profilies = Fb.Profile.LoadFromFile(@"F:/zzz/qqq/nnn.txt", true);

                Assert.Fail();
            }
            catch (Exception e)
            {
                if (e is AssertFailedException) throw;

                Assert.IsTrue(e.Message.Contains("Не удалось найти часть пути"));
            }
        }

        [TestMethod()]
        public void ImportFromFileTest()
        {
            string path = @"import.exp";
            ProfileStore ps = ProfileStore.Load(path);

            Fb.Profile.Import(ps.Profiles);

            List<Profile> profileFromBase = Fb.Profile.Load();

            Assert.AreEqual(3, profileFromBase.Count);
        }

        [TestMethod()]
        public void LoadProfilesTypeTest()
        {
            List<ProfileType> profileTypes = Fb.Profile.LoadProfilesType();

            Assert.AreEqual(3, profileTypes.Count);
        }

        [TestMethod()]
        public void ByFileExtTest()
        {
            try
            {
                Fb.Dictionary.ByFileExt(@"c:\1\1\1");
            }
            catch (Exception e)
            {
                Assert.IsTrue(e.Message.Contains("Последовательность не содержит"));
            }

        }

        [TestMethod()]
        public void ProfileTypeTest()
        {
            ProfileType profileType = Fb.Profile.LoadProfilesType()[0];
            ProfileType copyProfileType = new ProfileType(profileType);

            Assert.AreNotEqual(profileType.GetHashCode(), copyProfileType.GetHashCode());
            Assert.AreEqual(profileType.Id, copyProfileType.Id);
            Assert.AreEqual(profileType.Name, copyProfileType.Name);
            Assert.AreEqual(profileType.Const, copyProfileType.Const);

        }

        [TestMethod]
        public void PrfileCountOfPersonTest()
        {
            ObservableCollection<Profile> profilies = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt"); // Смесь двух лиц
            Profile profile = profilies.Where(n => n.Name == "Smes").FirstOrDefault();
            Assert.AreEqual(CountPerson.Two, profile.CountPerson);
            profile = profilies.Where(n => n.Name == "sled-1").FirstOrDefault();
            Assert.AreEqual(CountPerson.One, profile.CountPerson);

            profilies = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt"); // Смесь трех лиц
            profile = profilies.Where(n => n.Name == "smes").FirstOrDefault();
            Assert.AreEqual(CountPerson.Three, profile.CountPerson);
            profile = profilies.Where(n => n.Name == "Face-2").FirstOrDefault();
            Assert.AreEqual(CountPerson.One, profile.CountPerson);
        }

        [TestMethod()]
        public void SaveLoadTest()
        {
            string path = @"Smes 2x Genotypes Table.txt";
            string fileName = "4444.mgc";
            ObservableCollection<Profile> profilies = Fb.Profile.LoadFromFile(path);

            ProfileStore.Save(new ProfileStore
            {
                Name = fileName,
                Profiles = profilies.Select(n => new Profile
                {
                    Id = n.Id,
                    Name = n.Name,
                    TypeId = n.TypeId,
                    Locuses = new ObservableCollection<Locus>(n.Locuses)
                }).ToArray()
            }, fileName);

            ProfileStore ps = ProfileStore.Load(fileName); ;

            Assert.IsTrue(ps.Name.Contains("444.mgc"));
            Assert.AreEqual(9, ps.Profiles.Length);

            File.Delete(fileName);
        }

    }
}
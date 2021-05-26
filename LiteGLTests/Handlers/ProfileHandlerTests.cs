using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using LiteGL.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LiteGLTests.Handlers
{
    [TestClass]
    public class ProfileHandlerTests
    {
        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext)
        {
            if (testContext == null)
            {
                throw new ArgumentNullException(nameof(testContext));
            }

            Common.Res.Load();
            Fb.ClearDb();
        }

        [TestMethod()]
        public void HandlerProfile_AED()
        {
            // Подписываем наблюдателя на получение сообщений 
            ProfileVM observer = new ProfileVM();
            IDisposable cancellation = ProfileHandler.Item.Subscribe(observer);

            // Создание профиля
            Profile profile = new Profile
            {
                Name = "zzz",
                TypeId = ProfileType.ID_EXPERT,
                Locuses = new ObservableCollection<Locus>(new[] {
                    Common.BuildLocus(1, new[] {4, 6, 8}),
                    Common.BuildLocus(2, new[] {14, 16, 18}),
                    Common.BuildLocus(3, new[] {34, 36, 38}),
                })
            };

            ProfileHandler.Item.Add(profile);

            // Проверяем observer
            Assert.AreEqual(6, observer.Profiles.Count);
            Assert.AreEqual(3, observer.Profiles.Where(n => n.Id == profile.Id).First().Locuses.Count);
            Assert.AreEqual(7, observer.Profiles.Where(n => n.Id == profile.Id).First().Locuses.SelectMany(n => n.Allelies).Count());

            // Проверяем базу
            Assert.AreEqual(6, Fb.Profile.Load().Count);

            // Редактируем профиль
            profile.Name = "editedProfile";
            profile.TypeId = ProfileType.ID_CONTROL;
            profile.Locuses = new ObservableCollection<Locus>(new[] {
                    Common.BuildLocus(1, new[] {4, 6, 8}),
                    Common.BuildLocus(2, new[] {14, 16, 18}),
                    Common.BuildLocus(3, new[] {34, 36, 38}),
                });

            ProfileHandler.Item.Edit(profile);

            // Проверяем observer
            Profile editedProfileObserver = observer.Profiles.Where(n => n.Id == profile.Id).FirstOrDefault();
            Assert.AreEqual("editedProfile", editedProfileObserver.Name);
            Assert.AreEqual(ProfileType.ID_CONTROL, editedProfileObserver.TypeId);
            Assert.AreEqual("CSF1PO", editedProfileObserver.Locuses[0].Name);
            Assert.AreEqual(true, editedProfileObserver.Locuses[0].AllowCalc);
            // Проверяем базу
            Profile editedProfileDb = Fb.Profile.Load().Where(n => n.Id == profile.Id).FirstOrDefault();
            Assert.AreEqual("editedProfile", editedProfileDb.Name);
            Assert.AreEqual(ProfileType.ID_CONTROL, editedProfileDb.TypeId);

            // Удаляем профиль
            List<Profile> list = new List<Profile> {
                profile
            };
            ProfileHandler.Item.Delete(list);

            Assert.AreEqual(5, observer.Profiles.Count);
            Assert.AreEqual(5, Fb.Profile.Load().Count);

            // Отписываемся от подписки на получение уведомлений
            cancellation.Dispose();

            // Отправляем сообщение 
            ProfileHandler.Item.Add(profile);
            Assert.AreEqual(5, observer.Profiles.Count);
            Assert.AreEqual(6, Fb.Profile.Load().Count);

            ProfileHandler.Item.Delete(list);
            Assert.AreEqual(5, observer.Profiles.Count);
            Assert.AreEqual(5, Fb.Profile.Load().Count);

        }

        [TestMethod()]
        public void HandlerProfile_ChangeLocusAllele()
        {
            // Подписываем наблюдателя на получение сообщений 
            ProfileVM observer = new ProfileVM();
            IDisposable cancellation = ProfileHandler.Item.Subscribe(observer);

            // Создание профиля
            Profile profile = new Profile
            {
                Name = "zzz",
                TypeId = ProfileType.ID_EXPERT,
                Locuses = new ObservableCollection<Locus>(new[] {
                    Common.BuildLocus(1, new[] {4, 6, 8}),
                    Common.BuildLocus(2, new[] {20, 19, 18}),
                    Common.BuildLocus(3, new[] {34, 36, 38}),
                })
            };
            ProfileHandler.Item.Add(profile);

            // В существующий профиль добавляется локус
            Locus locus = Common.BuildLocus(4, new[] { 58, 45, 46 });
            ProfileHandler.Item.AddLocus(profile, locus);

            // Проверяем observer
            profile = observer.Profiles.Where(n => n.Id == profile.Id).First();
            Assert.AreEqual(4, profile.Locuses.Count());
            Assert.AreEqual(12, profile.Locuses.SelectMany(n => n.Allelies).Count());
            // Проверяем базу
            profile = Fb.Profile.Load().Where(n => n.Id == profile.Id).FirstOrDefault();
            Assert.AreEqual(4, profile.Locuses.Count());
            Assert.AreEqual(12, profile.Locuses.SelectMany(n => n.Allelies).Count());

            // Локус может редактироваться только в смысле добавления и удаления аллелей
            // Удаляется аллель
            Allele allele = profile.Locuses.SelectMany(n => n.Allelies).Where(n => n.Id == 58).First();

            ProfileHandler.Item.DeleteAllele(profile, allele);
            // Проверяем observer
            Assert.AreEqual(2, observer.Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == locus.Id).First()
                .Allelies.Count());
            // Проверяем базу
            Assert.AreEqual(2, Fb.Profile.Load(profile.Id).First()
                .Locuses.Where(n => n.Id == locus.Id).First()
                .Allelies.Count());

            // Добавляется аллель
            ProfileHandler.Item.AddAllele(profile, allele);
            // Проверяем observer
            Assert.AreEqual(3, observer.Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == locus.Id).First()
                .Allelies.Count());
            // Проверяем базу
            Assert.AreEqual(3, Fb.Profile.Load(profile.Id).First()
                .Locuses.Where(n => n.Id == locus.Id).First()
                .Allelies.Count());

            // Удаляется локус
            ProfileHandler.Item.DeleteLocus(profile, locus);

            // Проверяем observer
            profile = observer.Profiles.Where(n => n.Id == profile.Id).First();
            Assert.AreEqual(3, profile.Locuses.Count());
            Assert.AreEqual(9, profile.Locuses.SelectMany(n => n.Allelies).Count());
            // Проверяем базу
            profile = Fb.Profile.Load().Where(n => n.Id == profile.Id).FirstOrDefault();
            Assert.AreEqual(3, profile.Locuses.Count());
            Assert.AreEqual(9, profile.Locuses.SelectMany(n => n.Allelies).Count());
        }

        [TestMethod]
        public void ImportExpertTest()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");
            IEnumerable<Profile> equals = profiles.Where(n => n.Name == "Face-1");

            try
            {
                Profile.CheckAndRenameControlExperts(profiles, equals);
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;
                Assert.IsTrue(err.Message == string.Format(Common.Res.ExceptionNotExpertControl, "Face-1"));
            }

            Profile p1 = profiles.Where(n => n.Name == "Face-1").Select(n => new Profile(n) { TypeId = 2 }).FirstOrDefault();
            Profile p2 = new Profile(p1);
            Profile p3 = new Profile(p1);
            Profile p4 = new Profile(p1);
            Profile p5 = new Profile(p1);
            Profile p6 = new Profile(p1);
            Profile p7 = new Profile(p1);
            Profile p8 = new Profile(p1);
            Profile p9 = new Profile(p1);
            Profile p10 = new Profile(p1);
            Profile p11 = new Profile(p1);
            Profile p12 = new Profile(p1);
            Profile p13 = new Profile(p1);
            Profile p14 = new Profile(p1);

            IEnumerable<Profile> res = Profile.CheckAndRenameControlExperts(profiles, new []{ p1, p2 });
            Assert.AreEqual(1, res.Where(n => n.Name == "Face-1_1").Count());
            Assert.AreEqual(1, res.Where(n => n.Name == "Face-1_2").Count());

            res = Profile.CheckAndRenameControlExperts(profiles, new[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14}) ;
            Assert.AreEqual(1, res.Where(n => n.Name == "Face-1_1").Count());
            Assert.AreEqual(1, res.Where(n => n.Name == "Face-1_14").Count());
        }

    }
}

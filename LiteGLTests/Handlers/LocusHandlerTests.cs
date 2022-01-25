using HelLocus;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LiteGL.Handlers.Tests
{
    [TestClass()]
    public class LocusHandlerTests
    {
        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext)
        {
            Fb.ClearDb();
        }

        [TestMethod()]
        public void HandlerLocus_AED()
        {
            // Подписываем наблюдателя на получение сообщений 
            LocusVM to = new LocusVM();
            IDisposable cancellation = LocusHandler.Item.Subscribe(to);

            #region Create locus

            string locusName = "zzz";
            Locus locus = new Locus { Name = locusName, AllowCalc = false };
            LocusHandler.Item.Add(locus);

            // Проверяем observer
            Locus observerLocus = to.Locuses.Where(n => n.Name == locusName).FirstOrDefault();
            Assert.AreEqual(observerLocus.Name, locus.Name);
            Assert.AreEqual(observerLocus.MinFreq, 0);
            Assert.AreEqual(observerLocus.AllowCalc, false);
            Assert.AreEqual(40, to.Locuses.Count);

            // Проверяем базу
            List<Locus> baseLocuses = Fb.Locus.Load();
            Locus baseLocus = baseLocuses.Where(n => n.Name == locusName).FirstOrDefault();
            Assert.AreEqual(baseLocus.Name, locus.Name);
            Assert.AreEqual(baseLocus.MinFreq, 0);
            Assert.AreEqual(baseLocus.AllowCalc, false);
            Assert.AreEqual(40, baseLocuses.Count);
            #endregion

            #region Edit locus
            Mutations.Load();

            // Редактируем локус
            locus.Name = "editedLocus";
            locus.AllowCalc = true;
            LocusHandler.Item.Edit(locus);

            // Проверяем observer
            Locus editedLocusObserver = to.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault();
            Assert.AreEqual("editedLocus", editedLocusObserver.Name);
            Assert.AreEqual(true, editedLocusObserver.AllowCalc);

            // Проверяем базу
            Locus editedLocusDb = Fb.Locus.Load().Where(n => n.Id == locus.Id).FirstOrDefault();
            Assert.AreEqual("editedLocus", editedLocusDb.Name);
            Assert.AreEqual(true, editedLocusDb.AllowCalc);

            #endregion

            #region Delete locus
            List<Locus> list = new List<Locus>
            {
                locus
            };
            LocusHandler.Item.Delete(list);
            Assert.AreEqual(39, to.Locuses.Count);
            Assert.AreEqual(39, Fb.Locus.Load().Count);

            // Отписываемся от подписки на получение уведомлений
            cancellation.Dispose();

            // Отправляем сообщение 
            LocusHandler.Item.Add(locus);
            Assert.AreEqual(39, to.Locuses.Count);
            Assert.AreEqual(40, Fb.Locus.Load().Count);

            LocusHandler.Item.Delete(list);
            Assert.AreEqual(39, to.Locuses.Count);
            Assert.AreEqual(39, Fb.Locus.Load().Count);

            #endregion
        }

        [TestMethod()]
        public void HandlerLocus_AlleleAED()
        {

            // Подписываем наблюдателя на получение сообщений 
            LocusVM observer = new LocusVM();
            IDisposable cancellation = LocusHandler.Item.Subscribe(observer);
            Locus locus = observer.Locuses[1];
            int alleleCount = locus.Allelies.Count();

            // Создаем новые аллели и добавляем их в локус
            Allele allele = new Allele { Name = "NewAllele", Freq = 0.2, LocusId = locus.Id };
            Allele allele1 = new Allele { Name = "NewAllele1", Freq = 0.3, LocusId = locus.Id };
            LocusHandler.Item.AddAllele(allele);
            LocusHandler.Item.AddAllele(allele1);

            // Проверяем кэш, observer, базу
            Allele obAllele = observer.Locuses.SelectMany(n => n.Allelies).Where(n => n.Name == "NewAllele").FirstOrDefault();
            Assert.AreEqual(0, obAllele.Unknown);

            Assert.AreEqual(alleleCount + 2, observer.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault().Allelies.Count());
            Assert.AreEqual(alleleCount + 2, Fb.Locus.LoadAllele(locus.Id).Count());

            // Редактируем аллель
            allele.Name = "EditAllele";
            allele.Freq = 0.5;
            allele.Unknown = 0;
            LocusHandler.Item.EditAllele(allele);

            // Проверяем кэш, observer, базу
            Model.Allele fromObserver = observer.Locuses.SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id).FirstOrDefault();
            Model.Allele fromDb = Fb.Locus.Load().SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id).FirstOrDefault();

            Assert.AreEqual(allele.Name, fromObserver.Name); Assert.AreEqual(allele.Freq, fromObserver.Freq);
            Assert.AreEqual(allele.Name, fromDb.Name); Assert.AreEqual(allele.Freq, fromDb.Freq);

            // Удаляем аллели
            List<Allele> la = new List<Allele>
            {
                allele,
                allele1
            };
            LocusHandler.Item.DeleteAllele(la);
            cancellation.Dispose();

            // Проверяем кэш, observer, базу
            Assert.AreEqual(alleleCount, observer.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault().Allelies.Count());
            Assert.AreEqual(alleleCount, Fb.Locus.Load().Where(n => n.Id == locus.Id).FirstOrDefault().Allelies.Count());
        }

        [TestMethod()]
        public void HandlerLocus_LocusMove()
        {
            // Подписываем наблюдателя на получение сообщений 
            LocusVM observer = new LocusVM();
            IDisposable cancellation = LocusHandler.Item.Subscribe(observer);

            Locus fromLocus = observer.Locuses[1];
            Locus toLocus = observer.Locuses[2];
            int idx1 = fromLocus.Ord;
            int idx2 = toLocus.Ord;
            LocusHandler.Item.Move(fromLocus, toLocus);

            Assert.AreEqual(idx1, toLocus.Ord);
            Assert.AreEqual(idx2, fromLocus.Ord);

            LocusHandler.Item.Move(fromLocus, toLocus);
            Assert.AreEqual(idx2, toLocus.Ord);
            Assert.AreEqual(idx1, fromLocus.Ord);

            cancellation.Dispose();

        }

        [TestMethod()]
        public void HandlerLocus_Exception()
        {
            Locus locus = new Locus { Name = "CSF1PO", AllowCalc = true };

            try
            {
                // Попытка добавить локус с уже существующим именем
                LocusHandler.Item.Add(locus);
                Assert.Fail();
            }
            catch (Exception e)
            {
                Assert.IsTrue(e.Message.Contains("UNIQUE constraint failed"));
            };

            // Попытка изменить локус так, что новое имя совпадает уже с существующим

            Locus editLocus = Fb.Locus.Load(2).FirstOrDefault();
            editLocus.Name = "D7S820";
            try
            {
                LocusHandler.Item.Edit(editLocus);
                Assert.Fail();
            }
            catch (Exception e)
            {
                Assert.IsTrue(e.Message.Contains("UNIQUE constraint failed"));
            }

            // Попытка добавить слишком длинный локус (название больше 32)
            // Попытка добавить в локус аллель с уже существующим именем
            // Попытка добавить аллель со слишком длинным именем
        }
    }

}
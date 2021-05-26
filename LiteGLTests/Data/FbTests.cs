using LiteGL.CommonSet;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LiteGL.Data.Tests
{

    [TestClass()]
    public class FbTests
    {

        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext)
        {
            if (testContext == null)
            {
                throw new System.ArgumentNullException(nameof(testContext));
            }

            Fb.ClearDb();
        }

        [TestMethod()]
        public void LocusTest()
        {
            var locuses = Fb.Locus.Load();
            int cnt = locuses.Count();

            Locus locus = new Locus
            {
                Name = "test1",
                AllowCalc = true
            };
            Locus locus1 = new Locus
            {
                Name = "test3",
                AllowCalc = true
            };

            // Локус создается
            Fb.Locus.Add(locus);
            Assert.AreEqual(cnt + 1, Fb.Locus.Load().Count());

            // Локус меняется
            locus.Name = "test2";
            locus.AllowCalc = false;

            Fb.Locus.Edit(locus);

            Fb.Locus.Add(locus1);
            Assert.AreEqual(cnt + 2, Fb.Locus.Load().Count());

            // Меняется порядок сортировки локусов
            Fb.Locus.Move(locus, locus1);


            // Локус удаляется
            List<Locus> list = new List<Locus>
            {
                locus,
                locus1
            };
            Fb.Locus.Delete(list);

            Assert.AreEqual(cnt, Fb.Locus.Load().Count());

        }

        [TestMethod()]
        public void AlleleTest()
        {
            Allele allele = new Allele
            {
                Name = "Allele",
                Freq = 12.4,
                LocusId = 1
            };

            Allele allele1 = new Allele
            {
                Name = "Allele1",
                Freq = 11.4,
                LocusId = 1
            };

            Fb.Locus.AddAllele(allele);
            Fb.Locus.AddAllele(allele1);

            allele.Name = "Edit_allele";
            allele.Freq = 12.2;

            allele1.Name = "Edit_allele1";
            allele1.Freq = 10.2;

            Fb.Locus.EditAllele(allele);
            Fb.Locus.EditAllele(allele1);

            List<Allele> la = new List<Allele>();
            List<Allele> la1 = new List<Allele>();
            la.Add(allele);
            la1.Add(allele1);

            Fb.Locus.DeleteAllele(la);
            Fb.Locus.DeleteAllele(la1);

        }

        [TestMethod()]
        public void ProfileTest()
        {
            List<Profile> list = Fb.Profile.Load();

            Assert.IsTrue(list.Count > 0);
        }

        [TestMethod()]
        public void ClearDbTest()
        {
            Fb.ClearDb();
            List<Profile> list = Fb.Profile.Load();
            Assert.AreEqual(5, list.Count);
        }

        [TestMethod()]
        public void AddEditDeleteSynTest()
        {
            List<Synonym> list = Fb.Locus.LoadSynonym();
            Assert.AreEqual(1, list.Count);

            Locus locus = Fb.Locus.Load(21)[0];

            // Доабвление нового синонима
            Synonym sNew = Fb.Locus.AddSyn(locus, "test");
            list = Fb.Locus.LoadSynonym();
            Assert.AreEqual(2, list.Count);

            // Редактирование синонима
            Synonym s = list.Where(n => n.Id == sNew.Id).FirstOrDefault();
            s.Name = "edit";
            Fb.Locus.EditSyn(s);
            Synonym s1 = Fb.Locus.LoadSynonym(sNew.Id).FirstOrDefault();
            Assert.AreEqual("edit", s1.Name);

            // Удаление синонима
            Fb.Locus.DeleteSyn(new List<Synonym> { s });
            Assert.AreEqual(1, Fb.Locus.LoadSynonym().Count());
        }

        [TestMethod()]
        public void SetAdminPswdTest()
        {
            string s = SC.Item.GetSHA1("admin");

            Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.admin), s);

            string pswd = ScPswd.LoadAdmin().Pswd;

            Assert.AreEqual(s, pswd);
        }

        [TestMethod()]
        public void SaveSettingToDbTest()
        {
            string inStr = "test";
            Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.config), Settings.Item(NC.config), inStr);

            string outStr = Fb.Dictionary.LoadSettingFromDb(Settings.Item(NC.config));

            Assert.AreEqual(inStr, outStr);
        }

        [TestMethod()]
        public void GetInsertStatementTest()
        {
            DataTable db = Fb.Dictionary.GetDataTable(Fb.Connect, "ALLELE");
            List<string> list = Fb.Dictionary.GetInsertStatement(db);

            Assert.AreEqual(672, list.Count());

            db = Fb.Dictionary.GetDataTable(Fb.Connect, "LOCUS");

            Assert.AreEqual(38, db.Rows.Count);
        }

        [TestMethod()]
        public void LoadNonVersionDb()
        {
            ///Загружается база данных, в которой вообще нет данных о копируемых таблицых, т.е. таблицы COPY_TABLE
            ///Для такой базы данных копируется список предопределенных таблиц (см.LoadCopyTable)
            LoadFromDb loadFrom = new LoadFromDb("Data Source=nulversion");
            List<GroupTable> groupTables = loadFrom.LoadGroup(TargetBase.otherDb);
            List<CopyTable> copyTables = loadFrom.LoadCopyTable(groupTables, TargetBase.otherDb);
            loadFrom.Load(copyTables);

            DataTable dt = Fb.Dictionary.GetDataTable(Fb.Connect, "ALLELE");
            Assert.AreEqual(667, dt.Rows.Count);

            DataTable dt1 = Fb.Dictionary.GetDataTable(Fb.Connect, "PROFILE");
            Assert.AreEqual(5, dt1.Rows.Count);

            DataTable dt2 = Fb.Dictionary.GetDataTable(Fb.Connect, "SYNONYM");
            Assert.AreEqual(3, dt2.Rows.Count);

            int versionDb = loadFrom.TryGetDbVersion();
            Assert.AreEqual(1, versionDb);

            versionDb = loadFrom.TryGetDbVersion(TargetBase.otherDb);
            Assert.AreEqual(0, versionDb);
        }

        //[TestMethod()]
        public void LoadZerroDb()
        {
            LoadFromDb loadFrom = new LoadFromDb("Data Source=firstversion");
            List<GroupTable> groupTables = loadFrom.LoadGroup(TargetBase.otherDb);
            groupTables.Except(new List<GroupTable> { groupTables[0], groupTables[3] });

            List<CopyTable> copyTables = loadFrom.LoadCopyTable(groupTables, TargetBase.otherDb);
            loadFrom.Load(copyTables);

            DataTable dt = Fb.Dictionary.GetDataTable(Fb.Connect, "ALLELE");
            Assert.AreEqual(685, dt.Rows.Count);

            DataTable dt1 = Fb.Dictionary.GetDataTable(Fb.Connect, "PROFILE");
            Assert.AreEqual(3, dt1.Rows.Count);

            DataTable dt2 = Fb.Dictionary.GetDataTable(Fb.Connect, "SYNONYM");
            Assert.AreEqual(5, dt2.Rows.Count);

        }
    }
}
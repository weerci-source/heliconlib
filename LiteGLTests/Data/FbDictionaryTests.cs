using LiteGL.CommonSet;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace LiteGL.Data.Tests
{

    [TestClass()]
    public class FbDictionaryTests
    {
        [TestMethod()]
        public void LoadLangTest()
        {
            List<Lang> langs = Fb.Dictionary.LoadLang();

            Assert.AreEqual(langs[0].Name, "Russian");
            Assert.AreEqual(langs[1].Name, "English");
        }

        [TestMethod()]
        public void LoadUserPswdTest()
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                string adminPswd = ScPswd.LoadAdmin().Pswd;
                Assert.IsNotNull(adminPswd);

                string userPswd = ScPswd.LoadUser().Pswd;
                Assert.IsNotNull(userPswd);

                ScPswd.Clear();

                adminPswd = ScPswd.LoadAdmin().Pswd;
                userPswd = ScPswd.LoadUser().Pswd;
                string otherSetting = Fb.Dictionary.LoadSettingFromDb("DIR_E");

                Assert.IsTrue(String.IsNullOrEmpty(adminPswd));
                Assert.IsTrue(String.IsNullOrEmpty(userPswd));
                Assert.IsTrue(otherSetting.StartsWith("0M8R4KGxGuEAAAAAAAAAAAAAAAAAAAAAPgADAP7/"));

                ft.Rollback();
            }
        }

        [TestMethod()]
        public void LoadReportFromDbTest()
        {
            string res = Fb.Dictionary.LoadReportFromDb("COGNITION_KS_E");
            Assert.IsTrue(res.StartsWith("0M8R4KGxGuEAAAAAAAAAAAAAAAAAAAAAPgADAP7/CQAGAAAAAAAAAAAAAAABAAAAOAAAAAAAAAAAEAAA/v///wAAAAD+////AAAAADcAAAD"));
        }
    }
}
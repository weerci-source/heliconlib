using LiteGL.CommonSet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LiteGL.CommonSet.Tests
{
    [TestClass()]
    public class SCTests
    {
        [TestMethod()]
        public void GetHardIdLetterTest()
        {
            ScPswd.SaveUserPswd();
            Assert.AreEqual(SC.Item.GetSHA1(SC.Item.GetHardIdLetter()), ScPswd.LoadUser().Pswd);
        }
        [TestMethod()]
        public void SaveAdminPswdTest()
        {
            Common.Res.Load();
            try
            {
                // Менеее 6 символов
                ScPswd.SaveAdminPswd("!23d");
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;

                Assert.AreEqual(Common.Res.PasswordRule, err.Message);
            }

            try
            {
                // Нет цифр
                ScPswd.SaveAdminPswd("abcdefj");
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;

                Assert.AreEqual(Common.Res.PasswordRule, err.Message);
            }

            try
            {
                // Нет символов
                ScPswd.SaveAdminPswd("23abcdefj");
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;

                Assert.AreEqual(Common.Res.PasswordRule, err.Message);
            }

            try
            {
                // Нет заглавных букв
                ScPswd.SaveAdminPswd("23a~+bcdefj");
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;

                Assert.AreEqual(Common.Res.PasswordRule, err.Message);
            }

            ScPswd.SaveAdminPswd("Admin123!");

        }
        [TestMethod()]
        public void SaveModeratorPswdTest()
        {
            Common.Res.Load();
            try
            {
                // Менеее 6 символов
                ScPswd.SaveModeratorPswd("!23d");
                Assert.Fail();
            }
            catch (Exception err)
            {
                if (err is AssertFailedException) throw;

                Assert.AreEqual(Common.Res.ModeratorPasswordRule, err.Message);
            }

            // Нет цифр
            ScPswd.SaveModeratorPswd("abcdefj");
            // Нет символов
            ScPswd.SaveModeratorPswd("23abcdefj");

            ScPswd.SaveModeratorPswd("Moder123!");
        }

        [TestMethod()]
        public void GetHashTest()
        {
            string hash = SC.Item.GetHash(Common.Routing.CheckDomainBase(AppDomain.CurrentDomain.BaseDirectory) + "LiteGL.exe");
            
            Assert.AreNotEqual("", hash);
        }
    }
}
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LiteGL.CommonSet.Tests
{

#if TRIAL
    [TestClass()]
    public class TrialTests
    {
        [TestMethod()]
        public void CheckTest()
        {
            Trial.Check();

            // Триальный период продолжается
            Assert.IsFalse(Trial.IsTrialEnded());

            // Триальный период закончился
            TrialConst.Item.DateEnd = DateTime.Today.AddDays(-1);
            Assert.IsTrue(Trial.IsTrialEnded());

        }

        [TestMethod()]
        public void GetSetTrialDate()
        {
            long tick = DateTime.Now.Ticks;
            Trial.SetLastDate(tick);
            long getTick = Trial.GetLastDate();

            Assert.AreEqual(tick, getTick);
        }
    }
#endif
}
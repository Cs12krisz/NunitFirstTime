using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUsitTestFirstTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NUsitTestFirstTime.Tests
{
    [TestClass()]
    public class AlapTests
    {
        Alap alap = null;

        [TestInitialize]
        public void Setup()
        {
            alap = new Alap();
        }


        [TestMethod()]
        [DataRow("banan", 2, "baNan")]
        [DataRow("alma", 0, "Alma")]
        [DataRow("korte", 4, "kortE")]
        public void NagyBetuveTegyeTest(string bemenet, int index, string elvart)
        {

           string aktualis = alap.NagyBetuveTegye(bemenet, index);

            Assert.AreEqual(elvart, aktualis);
        }

        [TestMethod()]
        [DataRow("alma", -1)]
        [DataRow("alma", 4)]
        [DataRow("", 0)]
        public void NagyBetuveTegyeTestOutOfRange(string bemenet, int index)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => alap.NagyBetuveTegye(bemenet, index)
                );
        }

        [TestMethod()]
        [DataRow(null, 0)]
        [DataRow("alma", null)]
        public void NagyBetuveTegyeTestNullReferenceTest(string bemenet, int index)
        {
            Assert.ThrowsException<NullReferenceException>(
                () => alap.NagyBetuveTegye(bemenet, index)
                );
        }
    }
}
using System;
using BlastPuzzle.Core;
using NUnit.Framework;

namespace BlastPuzzle.Tests
{
    public class GardenTests
    {
        [Test]
        public void First_win_earns_a_star()
        {
            var g = Garden.New.Win(0);
            Assert.AreEqual(1, g.Cleared);
            Assert.AreEqual(1, g.Stars);
        }

        [Test]
        public void Replaying_an_old_level_earns_nothing()
        {
            var g = Garden.New.Win(0).Win(1);
            Assert.AreSame(g, g.Win(0));
        }

        [Test]
        public void A_task_spends_its_stars()
        {
            var g = new Garden(3, 3, 0).DoTask(2);
            Assert.AreEqual(1, g.Stars);
            Assert.AreEqual(1, g.TasksDone);
        }

        [Test]
        public void A_task_needs_enough_stars()
        {
            var g = new Garden(1, 1, 0);
            Assert.IsFalse(g.CanAfford(2));
            Assert.Throws<InvalidOperationException>(() => g.DoTask(2));
        }

        [Test]
        public void A_free_task_is_not_a_task()
        {
            Assert.IsFalse(new Garden(1, 1, 0).CanAfford(0));
        }

        [Test]
        public void Save_round_trips()
        {
            var g = Garden.Load(new Garden(12, 3, 4).Save());
            Assert.AreEqual((12, 3, 4), (g.Cleared, g.Stars, g.TasksDone));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("7")]            // the old save: cleared count only
        [TestCase("1,x,2")]
        [TestCase("1,-1,2")]
        public void Unreadable_save_starts_fresh(string text)
        {
            Assert.AreSame(Garden.New, Garden.Load(text));
        }
    }
}

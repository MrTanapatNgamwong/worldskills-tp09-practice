using Newtonsoft.Json.Bson;

namespace BakeryInventoryTesting
{
    public class Tests
    {
        private BakeryInventory _service;
        private BakeryItem item, item_1, item_2;
        [SetUp]
        public void Setup()
        {
            _service = new BakeryInventory();
            var expiredDate = DateTime.Now;
            item = new BakeryItem { Name = "a" , Price = 5 , Quantity = 1 , ExpirationDate = DateTime.Now.AddDays(5) };
            item_1 = new BakeryItem { Name = "Cake" , Price = 5 , Quantity = 1 , ExpirationDate = DateTime.Now.AddDays(5) };
            item_2 = new BakeryItem { Name = "b" , Price = 5 , Quantity = 1 , ExpirationDate = DateTime.Now.AddDays(-2) };
        }

        [Test]
        public void TestTrue()
        {
            Assert.IsTrue(_service.AddItem(item));
        }

        [Test]
        public void TestSameName()
        {
            Assert.IsTrue(_service.AddItem(item_1));
        }

        [Test]
        public void TestIsExpired()
        {
            Assert.IsTrue(_service.AddItem(item_2));
        }

        [Test]
        public void TestRemove()
        {
            _service.AddItem(item);
            Assert.IsTrue(_service.RemoveItems(item.Name));
        }

        [Test]
        public void TestGetTotalValue()
        {
            Assert.AreEqual(100, _service.GetTotalValue());
        }
    }
}
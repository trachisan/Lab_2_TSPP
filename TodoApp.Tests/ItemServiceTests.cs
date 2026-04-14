using Xunit;
namespace TodoApp.Tests
{
    public class ItemServiceTests
    {
 
        [Fact]
        public void Add_ValidTitle_ShouldAddItem()
        {
            var service = new ItemService();

            var item = service.Add("Test task");

            Assert.NotNull(item);
            Assert.Equal("Test task", item.Title);
        }

        [Fact]
        public void Add_EmptyTitle_ShouldThrowException()
        {
            var service = new ItemService();

            Assert.Throws<ArgumentException>(() => service.Add(""));
        }

        [Fact]
        public void Delete_ExistingTask_ShouldRemoveItem()
        {
            var service = new ItemService();
            var item = service.Add("Task to delete");

            service.Delete(item.Id);

            var deletedItem = service.GetById(item.Id);
            Assert.Null(deletedItem);
        }

        [Fact]
        public void Delete_NonExistingTask_ShouldThrowException()
        {
            var service = new ItemService();

            Assert.Throws<Exception>(() => service.Delete(999));
        }

        [Fact]
        public void MarkAsDone_ValidId_ShouldChangeStatus()
        {
            var service = new ItemService();
            var item = service.Add("Task to complete");

            service.Complete(item.Id);

            Assert.True(item.IsCompleted);
        }

        [Fact]
        public void MarkAsDone_InvalidId_ShouldThrowException()
        {
            var service = new ItemService();

            Assert.Throws<Exception>(() => service.Complete(999));
        }
    }
}
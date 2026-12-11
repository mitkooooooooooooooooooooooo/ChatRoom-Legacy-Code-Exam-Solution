using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            int messagesBefore = await this.dbContext.Messages.CountAsync();

            int messageId = await this.messageService.SaveMessageAsync(
                this.testDb.UniChatRoom.Id, this.testDb.GuestUser.Id, "Hello there");

            Assert.AreEqual(messagesBefore + 1, await this.dbContext.Messages.CountAsync());
            Message message = await this.dbContext.Messages.FindAsync(messageId);
            Assert.IsNotNull(message);
            Assert.AreEqual("Hello there", message.Content);
            Assert.AreEqual(this.testDb.UniChatRoom.Id, message.ChatRoomId);
            Assert.AreEqual(this.testDb.GuestUser.Id, message.OwnerId);
        }
    }
}

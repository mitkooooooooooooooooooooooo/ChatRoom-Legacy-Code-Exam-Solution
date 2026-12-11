using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            this.dbContext.Messages.Add(new Message
            {
                Content = "Test message",
                ChatRoomId = this.testDb.LondonChatRoom.Id,
                OwnerId = this.testDb.GuestUserTwo.Id
            });
            await this.dbContext.SaveChangesAsync();

            ChatRoomViewModel result = await this.chatService
                .GetChatDetailsAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(this.testDb.LondonChatRoom.Id, result.Id);
            Assert.AreEqual(this.testDb.GuestUser.UserName, result.CurrentUser);
            Assert.AreEqual(this.testDb.GuestUser.Id, result.OwnerId);
            Assert.AreEqual(1, result.Messages.Count());
            Assert.AreEqual("Test message", result.Messages.First().Content);
            Assert.AreEqual(this.testDb.GuestUserTwo.UserName, result.Messages.First().Owner);
            CollectionAssert.AreEquivalent(
                new[] { this.testDb.GuestUser.UserName, this.testDb.GuestUserTwo.UserName },
                result.Members);
        }

        [Test]
        public async Task Test_GetChatDetails_InvalidRoom_ReturnsNull()
        {
            ChatRoomViewModel result = await this.chatService.GetChatDetailsAsync(999, this.testDb.GuestUser.Id);

            Assert.IsNull(result);
        }

        [Test]
        public async Task Test_ExistsAndIsMember_ReturnCorrectValues()
        {
            Assert.IsTrue(await this.chatService.ExistsAsync(this.testDb.LondonChatRoom.Id));
            Assert.IsFalse(await this.chatService.ExistsAsync(999));
            Assert.IsTrue(await this.chatService.IsMemberAsync(this.testDb.LondonChatRoom.Id, this.testDb.GuestUserTwo.Id));
            Assert.IsFalse(await this.chatService.IsMemberAsync(this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_GetChatRoom_ReturnsCorrectInfo()
        {
            ChatRoomModel result = await this.chatService.GetChatRoomAsync(this.testDb.UniChatRoom.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(this.testDb.UniChatRoom.Id, result.Id);
            Assert.AreEqual(this.testDb.UniChatRoom.Name, result.Name);
            Assert.AreEqual(this.testDb.GuestUserTwo.Id, result.Owner);
            Assert.IsNull(await this.chatService.GetChatRoomAsync(999));
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            int roomsBefore = await this.dbContext.ChatRooms.CountAsync();

            int newId = await this.chatService.SaveChatRoomAsync("New Room", this.testDb.UserMaria.Id);

            Assert.AreEqual(roomsBefore + 1, await this.dbContext.ChatRooms.CountAsync());
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(newId);
            Assert.IsNotNull(room);
            Assert.AreEqual("New Room", room.Name);
            Assert.AreEqual(this.testDb.UserMaria.Id, room.OwnerId);
            Assert.IsTrue(await this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == newId && x.ChatUserId == this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int roomsBefore = await this.dbContext.ChatRooms.CountAsync();

            bool result = await this.chatService.DeleteChatRoomAsync(roomId);

            Assert.IsTrue(result);
            Assert.AreEqual(roomsBefore - 1, await this.dbContext.ChatRooms.CountAsync());
            Assert.IsFalse(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == roomId));
            Assert.IsFalse(await this.dbContext.ChatRoomsUsers.AnyAsync(x => x.ChatRoomId == roomId));
            Assert.IsTrue(await this.dbContext.ChatRooms.AnyAsync(c => c.Id == this.testDb.UniChatRoom.Id));
        }

        [Test]
        public async Task Test_DeleteChatRoom_InvalidRoom_ReturnsFalse()
        {
            int roomsBefore = await this.dbContext.ChatRooms.CountAsync();

            bool result = await this.chatService.DeleteChatRoomAsync(999);

            Assert.IsFalse(result);
            Assert.AreEqual(roomsBefore, await this.dbContext.ChatRooms.CountAsync());
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            bool result = await this.chatService.EditChatRoomAsync(this.testDb.UniChatRoom.Id, "Changed Name");

            Assert.IsTrue(result);
            Data.ChatRoom room = await this.testDb.CreateDbContext().ChatRooms.FindAsync(this.testDb.UniChatRoom.Id);
            Assert.AreEqual("Changed Name", room.Name);
            Assert.IsFalse(await this.chatService.EditChatRoomAsync(999, "Changed Name"));
        }
    }
}

using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        private Task<int> MembersCount(int chatRoomId)
            => this.dbContext.ChatRoomsUsers.CountAsync(x => x.ChatRoomId == chatRoomId);

        private Task<bool> IsMember(int chatRoomId, string userId)
            => this.dbContext.ChatRoomsUsers.AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            var result = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(this.testDb.UserMaria.Id, result.First().Id);
        }

        [Test]
        public async Task Test_GetUsersToAdd_AfterAdding_DoesNotContainUser()
        {
            await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id);

            var result = await this.userService.GetUsersToAddAsync(this.testDb.LondonChatRoom.Id);

            Assert.IsEmpty(result);
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int before = await this.MembersCount(roomId);

            bool result = await this.userService.AddUserToRoomAsync(
                roomId, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id);

            Assert.IsTrue(result);
            Assert.AreEqual(before + 1, await this.MembersCount(roomId));
            Assert.IsTrue(await this.IsMember(roomId, this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_AddUserToRoom_Duplicate_DoesNotAdd()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int before = await this.MembersCount(roomId);

            bool result = await this.userService.AddUserToRoomAsync(
                roomId, this.testDb.GuestUserTwo.Id, this.testDb.GuestUser.Id);

            Assert.IsFalse(result);
            Assert.AreEqual(before, await this.MembersCount(roomId));
        }

        [Test]
        public async Task Test_AddUserToRoom_InvalidRoomOrUser_ReturnsFalse()
        {
            int before = await this.dbContext.ChatRoomsUsers.CountAsync();

            Assert.IsFalse(await this.userService.AddUserToRoomAsync(
                999, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id));
            Assert.IsFalse(await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id, "invalid-user-id", this.testDb.GuestUser.Id));

            Assert.AreEqual(before, await this.dbContext.ChatRoomsUsers.CountAsync());
        }

        [Test]
        public async Task Test_AddUserToRoom_NonOwner_ReturnsFalse()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int before = await this.MembersCount(roomId);

            bool result = await this.userService.AddUserToRoomAsync(
                roomId, this.testDb.UserMaria.Id, this.testDb.GuestUserTwo.Id);

            Assert.IsFalse(result);
            Assert.AreEqual(before, await this.MembersCount(roomId));
            Assert.IsFalse(await this.IsMember(roomId, this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            var result = await this.userService.GetUsersToRemoveAsync(this.testDb.LondonChatRoom.Id);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(this.testDb.GuestUserTwo.Id, result.First().Id);
            Assert.IsFalse(result.Any(u => u.Id == this.testDb.GuestUser.Id));
            Assert.IsFalse(result.Any(u => u.Id == this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task Test_GetUsersToRemove_InvalidRoom_ReturnsEmpty()
        {
            var result = await this.userService.GetUsersToRemoveAsync(999);

            Assert.IsEmpty(result);
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int before = await this.MembersCount(roomId);

            bool result = await this.userService.RemoveUserFromRoomAsync(
                roomId, this.testDb.GuestUserTwo.Id, this.testDb.GuestUser.Id);

            Assert.IsTrue(result);
            Assert.AreEqual(before - 1, await this.MembersCount(roomId));
            Assert.IsFalse(await this.IsMember(roomId, this.testDb.GuestUserTwo.Id));
            Assert.IsTrue(await this.IsMember(roomId, this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_InvalidCases_ReturnFalse()
        {
            int before = await this.dbContext.ChatRoomsUsers.CountAsync();

            Assert.IsFalse(await this.userService.RemoveUserFromRoomAsync(
                999, this.testDb.GuestUserTwo.Id, this.testDb.GuestUser.Id));
            Assert.IsFalse(await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.UserMaria.Id, this.testDb.GuestUser.Id));
            Assert.IsFalse(await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id, "invalid-user-id", this.testDb.GuestUser.Id));
            Assert.IsFalse(await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id, this.testDb.GuestUser.Id, this.testDb.GuestUser.Id));

            Assert.AreEqual(before, await this.dbContext.ChatRoomsUsers.CountAsync());
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_NonOwner_ReturnsFalse()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            int before = await this.MembersCount(roomId);

            bool result = await this.userService.RemoveUserFromRoomAsync(
                roomId, this.testDb.GuestUser.Id, this.testDb.GuestUserTwo.Id);

            Assert.IsFalse(result);
            Assert.AreEqual(before, await this.MembersCount(roomId));
            Assert.IsTrue(await this.IsMember(roomId, this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task Test_UserExists_ReturnsCorrectValues()
        {
            Assert.IsTrue(await this.userService.UserExistsAsync(this.testDb.UserMaria.Id));
            Assert.IsFalse(await this.userService.UserExistsAsync("invalid-user-id"));
        }
    }
}

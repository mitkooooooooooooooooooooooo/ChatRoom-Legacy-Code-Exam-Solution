using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Home;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            HomeViewModel result = await this.homeService.GetUserChatRoomsAsync(this.testDb.GuestUser.Id);

            Assert.AreEqual(2, result.ChatRooms.Count);
            CollectionAssert.AreEquivalent(
                new[] { this.testDb.LondonChatRoom.Id, this.testDb.UniChatRoom.Id },
                result.ChatRooms.Select(c => c.Id));

            var london = result.ChatRooms.Single(c => c.Id == this.testDb.LondonChatRoom.Id);
            Assert.AreEqual(this.testDb.LondonChatRoom.Name, london.Name);
            Assert.AreEqual(this.testDb.GuestUser.UserName, london.Owner);

            var uni = result.ChatRooms.Single(c => c.Id == this.testDb.UniChatRoom.Id);
            Assert.AreEqual(this.testDb.GuestUserTwo.UserName, uni.Owner);
        }

        [Test]
        public async Task Test_GetUserRooms_UserWithoutRooms_ReturnsEmpty()
        {
            HomeViewModel result = await this.homeService.GetUserChatRoomsAsync(this.testDb.UserMaria.Id);

            Assert.IsNotNull(result.ChatRooms);
            Assert.IsEmpty(result.ChatRooms);
        }
    }
}

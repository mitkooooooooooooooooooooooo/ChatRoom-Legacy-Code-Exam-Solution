using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await this.dbContext.ChatRooms.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> IsMemberAsync(int chatRoomId, string userId)
        {
            return await this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);
        }

        public async Task<ChatRoomViewModel> GetChatDetailsAsync(int id, string currentUserId)
        {
            string currentUser = await this.dbContext.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();

            return await this.dbContext.ChatRooms
                .Where(c => c.Id == id)
                .Select(c => new ChatRoomViewModel
                {
                    Id = c.Id,
                    CurrentUser = currentUser,
                    OwnerId = c.OwnerId,
                    Messages = c.Messages
                        .OrderBy(m => m.Id)
                        .Select(m => new MessageViewModel
                        {
                            Content = m.Content,
                            Owner = m.Owner.UserName
                        })
                        .ToList(),
                    Members = c.Members.Select(m => m.ChatUser.UserName).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ChatRoomModel> GetChatRoomAsync(int id)
        {
            return await this.dbContext.ChatRooms
                .Where(c => c.Id == id)
                .Select(c => new ChatRoomModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Owner = c.OwnerId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveChatRoomAsync(string name, string ownerId)
        {
            Data.ChatRoom room = new Data.ChatRoom
            {
                Name = name,
                OwnerId = ownerId,
            };

            room.Members.Add(new ChatRoomUser
            {
                ChatUserId = ownerId,
            });

            await this.dbContext.ChatRooms.AddAsync(room);
            await this.dbContext.SaveChangesAsync();

            return room.Id;
        }

        public async Task<bool> DeleteChatRoomAsync(int id)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(c => c.Members)
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (room == null)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.RemoveRange(room.Members);
            this.dbContext.Messages.RemoveRange(room.Messages);
            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EditChatRoomAsync(int id, string name)
        {
            Data.ChatRoom room = await this.dbContext.ChatRooms.FindAsync(id);
            if (room == null)
            {
                return false;
            }

            room.Name = name;
            await this.dbContext.SaveChangesAsync();

            return true;
        }
    }
}

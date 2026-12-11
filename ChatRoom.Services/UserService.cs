using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services.Contracts;

using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<bool> UserExistsAsync(string userId)
        {
            return await this.dbContext.Users.AnyAsync(u => u.Id == userId);
        }

        public async Task<ICollection<ChatUser>> GetUsersToAddAsync(int chatRoomId)
        {
            return await this.dbContext.Users
                .Where(u => !u.IsMemberOf.Any(m => m.ChatRoomId == chatRoomId))
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<ICollection<ChatUser>> GetUsersToRemoveAsync(int chatRoomId)
        {
            string ownerId = await this.dbContext.ChatRooms
                .Where(c => c.Id == chatRoomId)
                .Select(c => c.OwnerId)
                .FirstOrDefaultAsync();

            return await this.dbContext.Users
                .Where(u => u.Id != ownerId && u.IsMemberOf.Any(m => m.ChatRoomId == chatRoomId))
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        public async Task<bool> AddUserToRoomAsync(int chatRoomId, string userId, string currentUserId)
        {
            if (!await this.IsOwnerAsync(chatRoomId, currentUserId)
                || !await this.UserExistsAsync(userId))
            {
                return false;
            }

            bool isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);
            if (isMember)
            {
                return false;
            }

            await this.dbContext.ChatRoomsUsers.AddAsync(new ChatRoomUser
            {
                ChatRoomId = chatRoomId,
                ChatUserId = userId,
            });
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveUserFromRoomAsync(int chatRoomId, string userId, string currentUserId)
        {
            if (!await this.IsOwnerAsync(chatRoomId, currentUserId) || userId == currentUserId)
            {
                return false;
            }

            ChatRoomUser membership = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(x => x.ChatRoomId == chatRoomId && x.ChatUserId == userId);
            if (membership == null)
            {
                return false;
            }

            this.dbContext.ChatRoomsUsers.Remove(membership);
            await this.dbContext.SaveChangesAsync();

            return true;
        }

        private async Task<bool> IsOwnerAsync(int chatRoomId, string userId)
        {
            return userId != null && await this.dbContext.ChatRooms
                .AnyAsync(c => c.Id == chatRoomId && c.OwnerId == userId);
        }
    }
}

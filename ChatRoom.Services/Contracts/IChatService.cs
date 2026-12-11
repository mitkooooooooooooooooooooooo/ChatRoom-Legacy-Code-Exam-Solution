using System.Threading.Tasks;

using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<bool> ExistsAsync(int id);

        Task<bool> IsMemberAsync(int chatRoomId, string userId);

        Task<ChatRoomViewModel> GetChatDetailsAsync(int id, string currentUserId);

        Task<ChatRoomModel> GetChatRoomAsync(int id);

        Task<int> SaveChatRoomAsync(string name, string ownerId);

        Task<bool> DeleteChatRoomAsync(int id);

        Task<bool> EditChatRoomAsync(int id, string name);
    }
}

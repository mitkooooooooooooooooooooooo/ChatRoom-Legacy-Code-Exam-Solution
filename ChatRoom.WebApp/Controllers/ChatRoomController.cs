using System.Threading.Tasks;

using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.WebApp.Claims;
using ChatRoom.WebApp.Models.ChatRoom;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService chatService;
        private readonly IUserService userService;

        public ChatRoomController(
            IChatService chatService,
            IUserService userService)
        {
            this.chatService = chatService;
            this.userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (!await this.chatService.ExistsAsync(id))
            {
                return this.NotFound();
            }

            if (!await this.chatService.IsMemberAsync(id, this.User.Id()))
            {
                return this.Unauthorized();
            }

            ChatRoomViewModel chatRoom = await this.chatService.GetChatDetailsAsync(id, this.User.Id());

            return View(chatRoom);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChatRoomFormModel model = new ChatRoomFormModel();

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            await this.chatService.SaveChatRoomAsync(model.Name, this.User.Id());

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            return this.View(room);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            await this.chatService.DeleteChatRoomAsync(room.Id);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            ChatRoomFormModel model = new ChatRoomFormModel
            {
                Name = room.Name,
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ChatRoomFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(id);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            if (!this.ModelState.IsValid)
            {
                return View(model);
            }

            await this.chatService.EditChatRoomAsync(id, model.Name);

            return this.RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            UserFormModel model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToAddAsync(chatRoomId),
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(string userId, UserFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null || !await this.userService.UserExistsAsync(userId))
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            if (!await this.userService.AddUserToRoomAsync(room.Id, userId, this.User.Id()))
            {
                return this.BadRequest();
            }

            return this.RedirectToAction(nameof(Details), new { id = room.Id });
        }

        [HttpGet]
        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(chatRoomId);
            if (room == null)
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            UserFormModel model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = room.Name,
                Users = await this.userService.GetUsersToRemoveAsync(chatRoomId),
            };

            return this.View(model);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(string userId, UserFormModel model)
        {
            ChatRoomModel room = await this.chatService.GetChatRoomAsync(model.Id);
            if (room == null || !await this.userService.UserExistsAsync(userId))
            {
                return this.NotFound();
            }

            if (this.User.Id() != room.Owner)
            {
                return this.Unauthorized();
            }

            if (!await this.userService.RemoveUserFromRoomAsync(room.Id, userId, this.User.Id()))
            {
                return this.BadRequest();
            }

            return this.RedirectToAction(nameof(Details), new { id = room.Id });
        }
    }
}

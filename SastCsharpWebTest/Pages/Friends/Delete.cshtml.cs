using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SastCsharpWebTest.Models;
using SastCsharpWebTest.Services;

namespace SastCsharpWebTest.Pages.Friends
{
    public class DeleteModel : PageModel
    {
        private readonly FriendService _friendService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(FriendService friendService, ILogger<DeleteModel> logger)
        {
            _friendService = friendService;
            _logger = logger;
        }

        [BindProperty]
        public Friend Friend { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var friend = _friendService.GetFriend(id);
            if (friend == null)
            {
                return NotFound();
            }

            Friend = friend;
            return Page();
        }

        public IActionResult OnPost()
        {
            if (_friendService.RemoveFriend(Friend.Id))
            {
                return RedirectToPage("./Index");
            }
            else
            {
                return NotFound();
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SastCsharpWebTest.Models;
using SastCsharpWebTest.Services;

namespace SastCsharpWebTest.Pages.Friends
{
    public class DetailsModel : PageModel
    {
        private readonly FriendService _friendService;

        public DetailsModel(FriendService friendService)
        {
            _friendService = friendService;
        }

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
    }
}
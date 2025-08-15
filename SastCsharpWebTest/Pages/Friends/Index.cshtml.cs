using Microsoft.AspNetCore.Mvc.RazorPages;
using SastCsharpWebTest.Models;
using SastCsharpWebTest.Services;

namespace SastCsharpWebTest.Pages.Friends
{
    public class IndexModel : PageModel
    {
        private readonly FriendService _friendService;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(FriendService friendService, ILogger<IndexModel> logger)
        {
            _friendService = friendService;
            _logger = logger;
        }

        public List<Friend> Friends { get; set; } = new List<Friend>();

        public void OnGet()
        {
            Friends = _friendService.Friends;
        }
    }
}
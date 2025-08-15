using Newtonsoft.Json;
using SastCsharpWebTest.Models;

namespace SastCsharpWebTest.Services
{
    public class FriendService
    {
        private readonly List<Friend> friends;
        private readonly ILogger<FriendService> logger;

        public FriendService(ILogger<FriendService> logger)
        {
            // Initialize friends from data.json.
            string jsonData = File.ReadAllText("src//data.json");
            friends = JsonConvert.DeserializeObject<Friend[]>(jsonData)!.ToList();
            this.logger = logger;
        }

        /// <summary>
        /// Get the List of all friends.
        /// </summary>
        public List<Friend> Friends => friends;

        /// <summary>
        /// Get specific friend by id.
        /// </summary>
        /// <param name="id">The ID of the specific friend.</param>
        /// <returns></returns>
        public Friend? GetFriend(int id) => friends.FirstOrDefault(friend => friend.Id == id);

        public bool RemoveFriend(int id) =>
            friends.Remove(friends.First(friend => friend.Id == id));
    }
}

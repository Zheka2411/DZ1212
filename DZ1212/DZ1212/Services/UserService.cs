
using UserSearchPagination.Models;

namespace UserSearchPagination.Services
{
    public class UserService
    {
        private List<User> users = new List<User>
        {
            new User{Id=1,Name="John",Age=25,Position="Developer"},
            new User{Id=2,Name="Anna",Age=30,Position="Manager"},
            new User{Id=3,Name="Mike",Age=22,Position="Tester"},
            new User{Id=4,Name="Sara",Age=28,Position="Designer"},
            new User{Id=5,Name="Alex",Age=35,Position="Developer"},
            new User{Id=6,Name="Kate",Age=26,Position="HR"},
            new User{Id=7,Name="Tom",Age=31,Position="Developer"},
            new User{Id=8,Name="Bob",Age=24,Position="Tester"},
            new User{Id=9,Name="Emma",Age=29,Position="Manager"},
            new User{Id=10,Name="Leo",Age=27,Position="Support"}
        };

        public List<User> GetUsers()
        {
            return users;
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using UserSearchPagination.Services;

namespace UserSearchPagination.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserService service;

        public UsersController(UserService service)
        {
            this.service = service;
        }

        public IActionResult Index(string search, int page = 1)
        {
            int pageSize = 3;

            var users = service.GetUsers();

            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u => u.Name.ToLower().Contains(search.ToLower())).ToList();
            }

            int totalUsers = users.Count();
            int totalPages = (int)Math.Ceiling((double)totalUsers / pageSize);

            var data = users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(data);
        }
    }
}

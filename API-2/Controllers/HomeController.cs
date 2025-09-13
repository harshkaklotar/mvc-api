using API_2.Data;
using API_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace API_2.Controllers
{
	public class HomeController : Controller
	{
		private readonly API_2Context _context;

		public HomeController(API_2Context context)
		{
			_context = context;
		}

		public IActionResult Index()
		{

			return View();
		}

		[HttpGet("home/userget")]

		public IActionResult userget()
		{
			var dic = _context.User.ToList();

			Dictionary<string , dynamic> dicget = new Dictionary<string , dynamic>();
			dicget["data"] = dic;
			dicget["total"]  = dic.Count;

			return Ok(dicget);
		}

        [HttpGet("home/userget/{id}")]
        public IActionResult userget(int id)
		{
			var u = _context.User.FirstOrDefault(e => e.id == id);
			if(u == null)
			{
				return NotFound(new { status = "error"  , message = "User not found"});
			}

			return Ok(u);
		}

		[HttpPost("home/useradd")]
		public async Task<IActionResult> useraddAsync([FromBody] User user)
		{
			if(user == null)
			{
				return BadRequest("user data is null");
			}
			_context.Add(user);
			await _context.SaveChangesAsync();
			return Ok(user);
		}

		[HttpDelete("home/userdetele/{id}")]

		public  async Task<IActionResult> userdeteleAsync(int id)
		{
			Console.WriteLine("id ++++++++" + id);
			var user = await _context.User.FirstOrDefaultAsync(e => e.id == id);
			if (user != null)
			{
				_context.User.Remove(user);
				await _context.SaveChangesAsync();
				return Ok("delete successfull");
			}
			Dictionary<string , dynamic> dic = new Dictionary<string , dynamic>();
			dic["status"] = "error";
			dic["message"] = "user not found";
			return Ok(dic);
		}

		[HttpPatch("home/updateUser/{id}")]

		public async Task<IActionResult> updateUserAsync(int id , [FromBody] User user)
		{
			var updateuser = await _context.User.FirstOrDefaultAsync(e => e.id == id);
			if (updateuser != null)
			{
				updateuser.todo = user.todo;
				updateuser.completed = user.completed;
				updateuser.userId = user.userId;

				_context.User.Update(updateuser);
				await _context.SaveChangesAsync();
				return Ok(updateuser);
			}
			return NotFound(new { status = "error", message = "User not found" });
		}
		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}

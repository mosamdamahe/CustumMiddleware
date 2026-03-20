using LLCorpInfo.Data;
using LLCorpInfo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace LLCorpInfo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardLLController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        public DashboardLLController(AppDbContext dbCont) {
            _dbContext= dbCont;
        }
        [HttpGet]
        public IActionResult GetLLDetails()
        {
            var List = _dbContext.ll_corpmember
                       .Where(x => x.id == 1).ToList()
                       .FirstOrDefault();



            return Ok(List);
        }
        [Authorize]
        [HttpGet("hello")]
        public IActionResult Hello()
        {
            Debug.WriteLine("🎯 Controller Action Executed");
            Console.WriteLine("From Hello Authorize");
            return Ok("Hello Middleware");
        }

     
        [HttpGet("secure")]
        public IActionResult SecureData()
        {
            Console.WriteLine("From Secure");
            return Ok("Protected Data");
        }

    }
}

using Microsoft.AspNetCore.Mvc;
using ProjectReact.Models.Request;
using ProjectReact.Models.Response;

namespace ProjectReact.Controllers
{
    public class ReactController : Controller
    {
        //Calculator
        [HttpPost("/Calculator")]
        public async Task<ActionResult> Calculator(Request request) 
        {
            var response = new Response();
            if (request != null) 
            {
                response = null;
            }
            return View(response);
        }
    }
}

using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIVersioningEx1.Controllers.v1
{
	
	[ApiController]
	[ApiVersion(1)]
	//[Route("api/v{version:apiVersion}/[controller]")]
	[Route("api/[controller]")]
	public class FruitsAPIController : ControllerBase
	{
		[HttpGet]
		public IActionResult GetFruits()
		{
			return  Ok(new string[] {"Apple","Mango"});
		}
	}
}

using Application.Features;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class ItemController : BaseController
    {
        public async Task<ActionResult<PageDto>> Get([FromQuery] ListItem.Query query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shop.Query.Orders.GetById;

namespace Shop.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WeatherForecastController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Route("/test")]
        public async Task<IActionResult> GetOrder()
        {
            var res = await _mediator.Send(new GetOrderByIdQuery(4));
            return Ok(res);
        }
    }
}

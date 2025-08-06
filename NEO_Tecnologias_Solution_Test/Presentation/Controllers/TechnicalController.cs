using MediatR;
using Service.TechnicalServices.DTOs;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace NEO_Tecnologias_Monolith.Controllers
{
    public class TechnicalController : Controller
    {
        private readonly IMediator _mediator;

        public TechnicalController(IMediator mediator)
            => _mediator = mediator;

        [HttpGet]
        public async Task<JsonResult> GetAllTechnicals()
        {
            var result = await _mediator.Send(new GetAllTechnicalsRequestDTO())
                ?? new GetAllTechnicalsResponseDTO();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}
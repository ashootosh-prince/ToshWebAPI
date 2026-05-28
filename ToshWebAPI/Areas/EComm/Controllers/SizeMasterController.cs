using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using BusinessEntities.EComm.ResponseDTO;
using BusinessService.EComm.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ToshWebAPI.Areas.EComm.Controllers
{
    [Area("EComm")]
    [Route("api/[controller]")]
    [ApiController]
    public class SizeMasterController : Controller
    {
        private readonly ISizeMasterService _sizeMasterService;

        public SizeMasterController(ISizeMasterService sizeMasterService)
        {
            _sizeMasterService = sizeMasterService;
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<SizeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<SizeMasterResponse>>), 404)]
        [HttpPost("GetAll")]
        public IActionResult GetAll(GetAllByUserId model)
        {
            var response = _sizeMasterService.GetAll(model);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [ProducesResponseType(typeof(ResultDto<SizeMasterResponse>), 200)]
        [ProducesResponseType(typeof(ResultDto<SizeMasterResponse>), 404)]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(long id)
        {
            var response = _sizeMasterService.GetById(id);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);

        }
        [ProducesResponseType(typeof(ResultDto<long>), 200)]
        [ProducesResponseType(typeof(ResultDto<long>), 400)]
        [HttpPost("Save")]
        public IActionResult Add(SizeMasterRequest viewModel)
        {
            var response = _sizeMasterService.Add(viewModel);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [ProducesResponseType(typeof(ResultDto<long>), 200)]
        [ProducesResponseType(typeof(ResultDto<long>), 400)]
        [HttpPost("Update")]
        public IActionResult Update(SizeMasterRequest viewModel)
        {
            var response = _sizeMasterService.Update(viewModel);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [ProducesResponseType(typeof(ResultDto<long>), 200)]
        [ProducesResponseType(typeof(ResultDto<long>), 400)]
        [HttpPost("Delete")]
        public IActionResult Delete([FromBody] ValueRequestInt model)
        {
            var response = _sizeMasterService.Delete(model.Id);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}

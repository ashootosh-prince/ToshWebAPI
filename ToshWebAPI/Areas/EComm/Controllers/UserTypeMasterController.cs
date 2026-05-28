using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using BusinessEntities.EComm.ResponseDTO;
using BusinessService.EComm.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ToshWebAPI.Areas.EComm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTypeMasterController : ControllerBase
    {
        private readonly IUserTypeMasterService _userTypeMasterService;
        public UserTypeMasterController(IUserTypeMasterService userTypeMasterService)
        {
            _userTypeMasterService = userTypeMasterService;
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]

        [HttpPost("GetAll")]
        public IActionResult GetAll(GetAllByUserId model)
        {
            var response = _userTypeMasterService.GetAll(model);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]
        [HttpPost("GetAllUserRights")]
        //public IActionResult GetAllUserRights(GetAllByUserId model)
        //{
        //    var response = _userTypeMasterService.GetAllUserRights(model);
        //    if (response.IsSuccess)
        //    {
        //        return Ok(response);
        //    }
        //    return NotFound(response);
        //}
        public IActionResult GetAllUserRights([FromBody] GetAllByUserId model)
        {
            var response = _userTypeMasterService.GetAllUserRights(model);

            if (!response.IsSuccess || response.Data == null || !response.Data.Any())
            {
                return NotFound(response);
            }

            return Ok(response);
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]
        [HttpGet("GetById")]
        public IActionResult GetById(long id)
        {
            var response = _userTypeMasterService.GetById(id);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]
        [HttpPost("Add")]
        public IActionResult Add(UserTypeMasterRequest viewModel)
        {
            var response = _userTypeMasterService.Add(viewModel);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]
        [HttpPost("Update")]
        public IActionResult Update(UserTypeMasterRequest viewModel)
        {
            var response = _userTypeMasterService.Update(viewModel);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 200)]
        [ProducesResponseType(typeof(ResultDto<IEnumerable<UserTypeMasterResponse>>), 404)]
        [HttpPost("Delete")]
        public IActionResult Delete(long id)
        {
            var response = _userTypeMasterService.Delete(id);
            if (response.IsSuccess)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
    }
}


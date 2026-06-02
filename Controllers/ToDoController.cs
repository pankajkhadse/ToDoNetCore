using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using ToDoApp.Data.models;
using ToDoApp.DTO;
using ToDoApp.Services;
//using ToDoApp.DTO;

namespace ToDoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDo _todo;
        public ToDoController(IToDo todo)
        {

            _todo = todo;

        }

        [HttpPost("create")]
        public async Task<ActionResult<ToDo>> create(ToDo todo)
        {
            try
            {
                if (todo == null)
                {
                    return BadRequest("Payload is not correct");
                }
                 var result = await _todo.CreateToDo(todo);
                return Ok(result);

            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }


        }

        [HttpGet("get-by-id{id}")]
        public async Task<ActionResult<ToDo>> GetToDo(int id)
        {
            try

            {
                var result = await _todo.GetById(id);
                if (result == null)
                {
                    return NotFound("the todo with provided id is not present");

                }
                return Ok(result);

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("delete-by-id{id}")]
         public async Task<ActionResult<ToDo>> DeleteToDO(int id)
        {
            try
            {
               var  result = await _todo.DeleteById(id);
                if (result == null)
                {
                    return NotFound("there is no todo whith specified id");
                }
                return Ok("the data is deleted");
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }

        [HttpPatch("update-patch{id}")]
        public async Task<ActionResult<ToDo>> UpdataeByIdPut( int id , DataUpdateDTO data)
        {
            try
            {
                var result = await _todo.UpdateByIdPut(id, data);
                if (result == null)
                {
                    return NotFound("the user with specified id is not present");
                }
                return Ok($"the data is updated successfully {data}");
            }
            catch (Exception ex )
            {

                return BadRequest($"{ex.Message}");
            }

            
        }

    }
}

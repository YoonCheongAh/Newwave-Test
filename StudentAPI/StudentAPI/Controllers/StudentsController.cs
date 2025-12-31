using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Interfaces;
using StudentAPI.Models;
namespace StudentAPI.Controllers
{
    #region snippetErrorCode
    public enum ErrorCode
    {
        StudentInfoRequired,
        StudentIDInUse,
        RecordNotFound,
        CouldNotCreateStudent,
        CouldNotUpdateStudent,
        CouldNotDeleteStundent
    }
    #endregion

    #region snippetDI
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        public StudentsController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        #endregion

        #region snippet
        [HttpGet]
        public IActionResult List()
        {
            return Ok(_studentRepository.All);
        }
        #endregion

        #region snippetCreate
        [HttpPost]
        public IActionResult Create([FromBody] Students student)
        {
            try
            {
                if (student == null)
                {
                    return BadRequest(ErrorCode.StudentInfoRequired.ToString());
                }
                bool studentExists = _studentRepository.DoesStudentExist(student.ID);
                if (studentExists) {
                    return StatusCode(StatusCodes.Status409Conflict, ErrorCode.StudentIDInUse.ToString());
                }
                _studentRepository.Insert(student);
            }
            catch(Exception)
            {
                return BadRequest(ErrorCode.CouldNotCreateStudent.ToString());
            }
            return Ok(student);
        }
        #endregion

        #region snippetEdit
        [HttpPut]
        public IActionResult Edit([FromBody] Students student)
        {
            try
            {
                if (student == null || !ModelState.IsValid)
                {
                    return BadRequest(ErrorCode.StudentInfoRequired.ToString());
                }
                var existingStudent = _studentRepository.Find(student.ID);
                if (existingStudent == null)
                {
                    return NotFound(ErrorCode.RecordNotFound.ToString());
                }
                _studentRepository.Update(student);
            }
            catch (Exception)
            {
                return BadRequest(ErrorCode.CouldNotUpdateStudent.ToString());
            }
            return NoContent();
        }
        #endregion

        #region snippetDelete
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            try
            {
                var item = _studentRepository.Find(id);
                if(item == null)
                {
                    return NotFound(ErrorCode.RecordNotFound.ToString());
                }
                _studentRepository.Delete(id);
            }
            catch(Exception)
            {
                return BadRequest(ErrorCode.CouldNotDeleteStundent.ToString());
            }
            return NoContent();
        }
        #endregion
    }
}

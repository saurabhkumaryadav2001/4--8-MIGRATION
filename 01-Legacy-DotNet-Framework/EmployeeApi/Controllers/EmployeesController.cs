using System;
using System.Linq;
using System.Net;
using System.Web.Http;
using EmployeeApi.Data;
using EmployeeApi.Models;
namespace EmployeeApi.Controllers
{
    [RoutePrefix("api/employees")]
    public class EmployeesController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            using (var db = new EmployeeContext()) return Ok(db.Employees.OrderBy(x => x.Id).ToList());
        }
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            using (var db = new EmployeeContext())
            {
                var employee = db.Employees.Find(id);
                return employee == null ? (IHttpActionResult)NotFound() : Ok(employee);
            }
        }
        [HttpPost, Route("")]
        public IHttpActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            employee.CreatedAtUtc = DateTime.UtcNow;
            using (var db = new EmployeeContext())
            {
                db.Employees.Add(employee); db.SaveChanges();
                return Content(HttpStatusCode.Created, employee);
            }
        }
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, Employee input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            using (var db = new EmployeeContext())
            {
                var employee = db.Employees.Find(id);
                if (employee == null) return NotFound();
                employee.Name = input.Name; employee.Email = input.Email; employee.Department = input.Department;
                db.SaveChanges(); return Ok(employee);
            }
        }
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            using (var db = new EmployeeContext())
            {
                var employee = db.Employees.Find(id);
                if (employee == null) return NotFound();
                db.Employees.Remove(employee); db.SaveChanges(); return StatusCode(HttpStatusCode.NoContent);
            }
        }
    }
}

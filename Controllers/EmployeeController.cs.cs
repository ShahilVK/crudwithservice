using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeeController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var emp = _service.GetById(id);
        if (emp == null) return NotFound();
        return Ok(emp);
    }

    [HttpPost]
    public IActionResult Add(Employee emp)
    {
        var newEmp = _service.Add(emp);
        return Ok(newEmp);
    }

    [HttpPut]
    public IActionResult Update(Employee emp)
    {
        var updated = _service.Update(emp);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _service.Delete(id);
        if (!deleted) return NotFound();

        return Ok("Employee Deleted Successfully");
    }
}

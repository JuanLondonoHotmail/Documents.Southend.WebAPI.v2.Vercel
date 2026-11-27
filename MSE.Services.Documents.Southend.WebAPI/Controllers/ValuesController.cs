using Microsoft.AspNetCore.Mvc;

namespace MSE.Services.Documents.Southend.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ValuesController : ControllerBase
{
    [HttpGet]
    public string[] Get() => ["value1", "value2"];

    [HttpGet("{id:int}")]
    public string Get(int id) => "value";

    [HttpPost]
    public IActionResult Post([FromBody] string value) => NoContent();

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] string value) => NoContent();

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => NoContent();
}

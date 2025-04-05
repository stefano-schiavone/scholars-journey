using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    // http://localhost:5000/api/test/error
    [HttpGet("error")]
    public IActionResult ThrowError()
    {
        throw new Exception("This is a test error!");
    }
}

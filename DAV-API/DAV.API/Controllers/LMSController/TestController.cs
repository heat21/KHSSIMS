using DAV.API.Helper;
using Microsoft.AspNetCore.Mvc;

namespace DAV.API.Controllers.LMSController
{
    [Route("api/bio")]
    public class TestController : Controller
    {
       

        [HttpGet("create")]
        public async Task<IActionResult> CreateEmployee()
        {
           

            await BiometricHelper.CreateEmployeeAsync(
                empCode: "1111",
                departmentId: 1,
                firstName: "Exceed",
                lastName: "Exceed",
                areaIds: new List<int> { 1, 2 }
            );

            return Content("✅ CreateEmployeeAsync called.");
        }

        [HttpGet("check")]
        public async Task<IActionResult> IsEmployeePresent(string empCode, DateTime date)
        {
            

            bool isPresent = await BiometricHelper.IsEmployeePresentAsync(empCode, date);
            return Content($"👤 Employee '{empCode}' is {(isPresent ? "✅ present" : "❌ not present")} on {date}");
        }

        
    }
}

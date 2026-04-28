using Practical12.Models;
using Practical12.Services; 
using System.Web.Mvc;

// The contoller ONLY HANDLES the incoming HTTP requests.
// The business logic is handled by service layer following abstraction.
// Please also checkout Service and Database layers to see how the ADO.NET operations are implemented.
namespace Practical12.Controllers
{
    // Proper Namings are followed for the controller and its actions for readability
    // so that I don't need to comment what the particular piece of code is doing.
    // Controller to handle UI requests and pass them to AdoService
    public class AdoController : Controller
    {
        // _ is a common convention to name a private field for service layer.
        private readonly AdoService _service = new AdoService();

        // Test 1
        public ActionResult Test1()
        {
            ViewBag.EmployeeList = _service.Test1GetAllEmployees();
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Test1Insert(EmployeeViewModel emp)
        {
            if (ModelState.IsValid)
            {
                _service.Test1Insert(emp);
                TempData["Message"] = "Employee successfully inserted for Test 1.";
                return RedirectToAction("Test1");
            }
            ViewBag.EmployeeList = _service.Test1GetAllEmployees();
            return View("Test1", emp);
        }

        [HttpPost]
        public ActionResult Test1BatchActions(string actionType)
        {
            // pattern switch used to follow best bractices.
            switch (actionType)
            {
                case "Seed": _service.Test1SeedData(); break;
                case "UpdateFirst": _service.Test1UpdateFirstName(); break;
                case "UpdateMid": _service.Test1UpdateMiddleNames(); break;
                case "DeleteTwo": _service.Test1DeleteLessThanTwo(); break;
                case "DeleteAll": _service.Test1DeleteAll(); break;
            }
            // Using TempData to pass a succes message to the redirected action.
            // TempData is ideal for this as it persists until the next request.
            TempData["Message"] = $"Batch action '{actionType}' executed successfully.";
            return RedirectToAction("Test1");
        }

        // Test 2
        public ActionResult Test2()
        {
            ViewBag.TotalSalary = _service.Test2GetTotalSalaries();
            ViewBag.NullMiddleNames = _service.Test2CountNullMiddleNames();
            ViewBag.EmployeesBefore2000 = _service.Test2GetEmployeesBornBefore2000();

            ViewBag.EmployeeList = _service.Test2GetAllEmployees();
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        public ActionResult Test2BatchActions(string actionType)
        {
            if (actionType == "Seed")
            {
                _service.Test2SeedData();
                TempData["Message"] = "Test 2 data seeded successfully.";
            }
            return RedirectToAction("Test2");
        }

        [HttpPost]
        public ActionResult Test3BatchActions(string actionType)
        {
            if (actionType == "Seed")
            {
                _service.Test3SeedData();
                TempData["Message"] = "Test 3 relational data seeded successfully.";
            }
            return RedirectToAction("Test3");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Test2Insert(EmployeeViewModel emp)
        {
            if (ModelState.IsValid)
            {
                _service.Test2Insert(emp);
                TempData["Message"] = "Employee successfully inserted for Test 2.";
                return RedirectToAction("Test2");
            }

            ViewBag.TotalSalary = _service.Test2GetTotalSalaries();
            ViewBag.NullMiddleNames = _service.Test2CountNullMiddleNames();
            ViewBag.EmployeesBefore2000 = _service.Test2GetEmployeesBornBefore2000();
            ViewBag.EmployeeList = _service.Test2GetAllEmployees();

            return View("Test2", emp);
        }

        // Test 3
        public ActionResult Test3(string queryType = null)
        {
            // Used routing for the query buttons to pass the query type as a parameter to the action.
            // If the user clicked a query button, run your generic method and pass the DataTable to the view
            if (!string.IsNullOrEmpty(queryType))
            {
                ViewBag.QueryResult = _service.Test3RunQuery(queryType);
                ViewBag.CurrentQuery = queryType;
            }

            ViewBag.EmployeeList = _service.Test3GetAllEmployees();
            ViewBag.DesignationList = _service.Test3GetAllDesignations();
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        public ActionResult Test3InsertDesignation(string designationName)
        {
            if (!string.IsNullOrWhiteSpace(designationName))
            {
                _service.Test3InsertDesignation(designationName);
                TempData["Message"] = "Designation inserted via Stored Procedure.";
            }
            return RedirectToAction("Test3");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Test3Insert(EmployeeViewModel emp)
        {
            if (ModelState.IsValid)
            {
                _service.Test3InsertEmployee(emp);
                TempData["Message"] = "Employee inserted via Stored Procedure.";
                return RedirectToAction("Test3");
            }

            ViewBag.EmployeeList = _service.Test3GetAllEmployees();
            ViewBag.DesignationList = _service.Test3GetAllDesignations();
            return View("Test3", emp);
        }
    }
}
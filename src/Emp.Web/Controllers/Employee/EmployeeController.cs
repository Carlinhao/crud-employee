using Emp.Web.Core;
using Emp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Emp.Web.Controllers.Employee;

public class EmployeeController(IEmployeeHttp employeeHttp,
                                IDepartmentHttp departmentHttp,
                                IOccupationHttp occupationHttp) : Controller
{
    public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var pagination = new PaginationViewModel
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var response = await employeeHttp.GetAllAsync(pagination);

        ViewBag.MaxItemPage = response.Pagination?.PageSize ?? pageSize;
        ViewBag.CurrentPage = response.Pagination?.PageNumber ?? pageNumber;
        ViewBag.QuantityPage = response.Pagination?.TotalPages ?? 1;

        return View(response);
    }

    public async Task<IActionResult> Create()
    {
        var department = await departmentHttp.GetAllAsync();
        var occupatioon = await occupationHttp.GetAllAsync();
        
        ViewData["Department"] = department;
        ViewData["Occupation"] = occupatioon;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] EmployeeViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        try
        {
            await employeeHttp.PostAsync(viewModel);
            TempData["Success"] = "Funcionário criado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Erro ao criar o funcionário. Tente novamente.");
            return View(viewModel);
        }
    }
    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await employeeHttp.DeleteAsync(id);
            TempData["Success"] = "Funcionário excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["Error"] = "Erro ao excluir o funcionário.";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Update(int? id)
    { 
        if (id is null)
        {
            return NotFound();
        }

        var user = await employeeHttp.GetByIdAsync(id.Value);

        var department = await departmentHttp.GetAllAsync();
        var occupatioon = await occupationHttp.GetAllAsync();

        ViewData["Department"] = department;
        ViewData["Occupation"] = occupatioon;

        return View("Update", user);
    }
    
    [HttpPost, ActionName("Update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromForm] EmployeeViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var department = await departmentHttp.GetAllAsync();
            var occupatioon = await occupationHttp.GetAllAsync();

            ViewData["Department"] = department;
            ViewData["Occupation"] = occupatioon;

            return View(viewModel);
        }

        try
        {
            await employeeHttp.PutAsync(viewModel);
            TempData["Success"] = "Funcionário atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            TempData["Error"] = "Erro ao atualizar o funcionário.";
            return RedirectToAction(nameof(Index));
        }
    }
}
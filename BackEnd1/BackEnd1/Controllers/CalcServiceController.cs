using Backend1.Models;
using Backend1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend1.Controllers;

public class CalcServiceController : Controller
{
    private readonly ICalcService _calcService;

    public CalcServiceController(ICalcService calcService)
    {
        _calcService = calcService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult PassUsingModel()
    {
        CalcResult model = _calcService.GetRandomCalc();
        return View(model);
    }

    public IActionResult PassUsingViewData()
    {
        CalcResult model = _calcService.GetRandomCalc();

        ViewData["First"] = model.First;
        ViewData["Second"] = model.Second;
        ViewData["Add"] = model.Add;
        ViewData["Sub"] = model.Sub;
        ViewData["Mult"] = model.Mult;
        ViewData["Div"] = model.Div;

        return View();
    }

    public IActionResult PassUsingViewBag()
    {
        CalcResult model = _calcService.GetRandomCalc();

        ViewBag.First = model.First;
        ViewBag.Second = model.Second;
        ViewBag.Add = model.Add;
        ViewBag.Sub = model.Sub;
        ViewBag.Mult = model.Mult;
        ViewBag.Div = model.Div;

        return View();
    }

    public IActionResult AccessServiceDirectly()
    {
        return View();
    }
}


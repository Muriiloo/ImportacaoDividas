using EstudoMVC.Data;
using EstudoMVC.Models;
using EstudoMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EstudoMVC.Controllers;

public class HomeController : Controller
{
    private readonly IImportarDividaService _service;
    private readonly AppDbContext _dbContext;

    public HomeController(IImportarDividaService service, AppDbContext dbContext)
    {
        _service = service;
        _dbContext = dbContext;
    }

    public IActionResult Index()
    {
        var model = new ImportacaoViewModel();
        var dividas = _dbContext.Dividas.ToList();

        model.Dividas.Dividas = dividas;

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ImportarDivida(IFormFile arquivo)
    {
        if(arquivo == null || arquivo.Length == 0)
        {
            TempData["Erro"] = "Selecione um arquivo válido.";
            return RedirectToAction("Index");
        }

        var resultadoImportacao = await _service.ImportarArquivo(arquivo);

        var model = new ImportacaoViewModel
        {
            Erros = resultadoImportacao.Erros,
            TotalFalhas = resultadoImportacao.Erros.Count,
            TotalImportados = resultadoImportacao.Linhas
        };

        model.Dividas.Dividas = _dbContext.Dividas.ToList();

        return View("Index",model);
    }

}

namespace EstudoMVC.Services;

public interface IImportarDividaService
{
    Task<ImportacaoResultado> ImportarArquivo(IFormFile arquivo);
}

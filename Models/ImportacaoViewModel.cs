namespace EstudoMVC.Models;

public class ImportacaoViewModel
{
    public int TotalImportados { get; set; }
    public int TotalFalhas { get; set; }
    public List<Errors> Erros { get; set; } = new();
    public DividasViewModel Dividas { get; set; } = new();
}

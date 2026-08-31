using CsvHelper.Configuration;

namespace EstudoMVC.Models;

public class DividaMap : ClassMap<Divida>
{
    public DividaMap()
    {
        Map(d => d.Cpf).Name("CPF");
        Map(d => d.Cliente).Name("Nome");
        Map(d => d.ValorDivida).Name("ValorDivida");
        Map(d => d.Vencimento).Name("DataVencimento").TypeConverterOption.Format("dd/MM/yyyy");
        Map(d => d.Telefone).Name("Telefone");
        Map(d => d.Status).Name("Status");
        Map(d => d.CredorOriginal).Name("CredorOriginal");
    }
}

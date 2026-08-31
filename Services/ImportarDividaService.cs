using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using EstudoMVC.Data;
using EstudoMVC.Models;
using System.Globalization;

namespace EstudoMVC.Services;

public class ImportarDividaService : IImportarDividaService
{
    private readonly AppDbContext _dbContext;

    public ImportarDividaService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ImportacaoResultado> ImportarArquivo(IFormFile arquivo)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,
            Delimiter = ";"
        };

        using var stream = arquivo.OpenReadStream();
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<DividaMap>();

        List<Errors> erros = [];
        var linha = 0;
        int importados = 0;

        while (csv.Read())
        {
            linha++;
            Divida divida;

            try
            {
                divida = csv.GetRecord<Divida>();
            }
            catch (TypeConverterException)
            {
                erros.Add(new("Erro de conversão", $"A linha {linha} possui um valor inválido."));
                continue;
            }
            catch (CsvHelper.MissingFieldException)
            {
                erros.Add(new("Campo ausente", $"A linha {linha} está vazia."));
                continue;
            }

            _dbContext.Dividas.Add(divida);

        }

        await _dbContext.SaveChangesAsync();

        var resultado = new ImportacaoResultado(importados, erros, linha);
        return resultado;
    }
}

public static class ValidaCPF
{
    public static bool IsCpf(string cpf)
    {
        int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        string tempCpf;
        string digito;
        int soma;
        int resto;
        cpf = cpf.Trim();
        cpf = cpf.Replace(".", "").Replace("-", "");
        if (cpf.Length != 11)
            return false;
        tempCpf = cpf.Substring(0, 9);
        soma = 0;

        for (int i = 0; i < 9; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];
        resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;
        digito = resto.ToString();
        tempCpf = tempCpf + digito;
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];
        resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;
        digito = digito + resto.ToString();
        return cpf.EndsWith(digito);
    }
}


public record ImportacaoResultado(int Importados, List<Errors> Erros, int Linhas);
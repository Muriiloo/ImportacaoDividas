using EstudoMVC.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstudoMVC.Models;

public class Divida
{
    [Key, Column("id")]
    public int Id { get; set; }
    [Column("cpf"), Required]
    public string Cpf { get; set; } = string.Empty;
    [Column("cliente"), Required]
    public string Cliente { get; set; } = string.Empty;
    [Column("valor_divida"), Required]
    public decimal ValorDivida { get; set; }
    [Column("vencimento"), Required]
    public DateOnly Vencimento { get; set; }
    [Column("telefone")]
    public string Telefone { get; set; } = string.Empty;
    [Column("status"), Required]
    public StatusEnum Status { get; set; }
    [Column("credor_original")]
    public string CredorOriginal { get; set; } = string.Empty;
}

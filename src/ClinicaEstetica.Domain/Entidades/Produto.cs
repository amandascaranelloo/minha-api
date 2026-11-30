using ClinicaEstetica.Domain.Comum;

namespace ClinicaEstetica.Domain.Entidades;

/// <summary>Produto/insumo com controle de estoque (toxina, ácido, máscara, luva...).</summary>
public class Produto : EntidadeDaClinica
{
    public required string Nome { get; set; }
    public string? Marca { get; set; }
    /// <summary>Unidade de medida: "un", "ml", "g", "frasco"...</summary>
    public string Unidade { get; set; } = "un";
    public decimal QuantidadeEmEstoque { get; set; }
    public decimal EstoqueMinimo { get; set; }
    public decimal CustoUnitario { get; set; }
    public bool Ativo { get; set; } = true;

    /// <summary>
    /// Muda a cada alteração de estoque. Se duas pessoas mexerem no mesmo produto ao mesmo tempo,
    /// a segunda recebe um erro de conflito em vez de sobrescrever a quantidade da primeira.
    /// </summary>
    public Guid Versao { get; set; } = Guid.NewGuid();

    public void MovimentarEstoque(decimal quantidade)
    {
        QuantidadeEmEstoque += quantidade;
        Versao = Guid.NewGuid();
    }
}

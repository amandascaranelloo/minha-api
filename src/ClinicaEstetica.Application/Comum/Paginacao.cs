namespace ClinicaEstetica.Application.Comum;

public record ResultadoPaginado<T>(IReadOnlyList<T> Itens, int Pagina, int TamanhoPagina, int Total);

public static class Paginacao
{
    public static (int Pagina, int Tamanho) Normalizar(int pagina, int tamanho) =>
        (Math.Max(1, pagina), Math.Clamp(tamanho, 1, 100));
}

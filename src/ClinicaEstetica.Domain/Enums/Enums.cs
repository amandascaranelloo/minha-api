namespace ClinicaEstetica.Domain.Enums;

public enum PerfilUsuario
{
    Administrador = 1,
    Recepcao = 2,
    Profissional = 3
}

public enum StatusAgendamento
{
    Agendado = 1,
    Confirmado = 2,
    Realizado = 3,
    Cancelado = 4,
    NaoCompareceu = 5
}

public enum TipoMovimentacaoEstoque
{
    Entrada = 1,
    SaidaPorAtendimento = 2,
    Ajuste = 3
}

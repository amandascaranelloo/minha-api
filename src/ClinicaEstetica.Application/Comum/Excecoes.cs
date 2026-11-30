namespace ClinicaEstetica.Application.Comum;

/// <summary>Registro não existe (ou é de outra clínica). Vira HTTP 404.</summary>
public class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>Conflito com dados existentes (ex.: horário ocupado, e-mail repetido). Vira HTTP 409.</summary>
public class ConflitoException(string mensagem) : Exception(mensagem);

/// <summary>Regra de negócio não atendida (ex.: estoque insuficiente). Vira HTTP 400.</summary>
public class RegraDeNegocioException(string mensagem) : Exception(mensagem);

/// <summary>E-mail ou senha incorretos. Vira HTTP 401.</summary>
public class CredenciaisInvalidasException() : Exception("E-mail ou senha inválidos.");

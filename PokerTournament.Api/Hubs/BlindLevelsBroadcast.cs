using Microsoft.AspNetCore.SignalR;
using PokerTournament.Application.DTOs.Responses;
using PokerTournament.Application.Services;

namespace PokerTournament.Api.Hubs;

/// <summary>
/// Aviso em tempo real depois de regravar os níveis de blinds (SPEC-20261202-1956), o mesmo para a rota aninhada do painel
/// e para a rota direta do terminal: <c>TimerStateChanged</c> com o estado novo do relógio (os níveis mudaram — o atual pode
/// ter outra duração e o "Próximo" pode voltar) e <c>BlindLevelsUpdated</c> para as telas que listam os níveis (terminal,
/// telão no celular, área do jogador e aba Blinds) relerem a lista. Melhor esforço: a gravação já foi feita.
/// </summary>
public static class BlindLevelsBroadcast
{
    public const string EventName = "BlindLevelsUpdated";

    public static async Task SendAsync(
        IHubContext<TournamentHub> hub, Guid tournamentId, TimerStateResponse state,
        TournamentService.BlindLevelsChange change, CancellationToken ct)
    {
        try
        {
            var group = hub.Clients.Group($"tournament_{tournamentId}");
            await group.SendAsync("TimerStateChanged", state, ct);
            await group.SendAsync(EventName, new
            {
                tournamentId,
                levelCount = change.LevelCount,
                fromLevel = change.FirstChangedLevel,
            }, ct);
        }
        catch (Exception)
        {
            // Sem tempo real, as telas releem sozinhas na próxima consulta
        }
    }
}

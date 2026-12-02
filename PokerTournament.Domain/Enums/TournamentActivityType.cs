namespace PokerTournament.Domain.Enums;

/// <summary>Tipos de atividade do torneio que não envolvem dinheiro (histórico do terminal).</summary>
public enum TournamentActivityType
{
    TablesDrawn,        // mesas sorteadas (ou sorteadas de novo)
    PlayerMoved,        // jogador mudou de mesa/lugar (inclusive balanceamento e quebra de mesa)
    PlayersSwapped,     // dois jogadores trocaram de lugar
    PlayerSeated,       // jogador inscrito sentou sozinho num lugar livre (inscrição) — ou o resumo do lote
    TableBroken,        // mesa quebrada e jogadores redistribuídos
    PlayerRemoved,      // inscrição desfeita
    PlayerCreated,      // jogador novo cadastrado pelo torneio (painel ou terminal) — SPEC-20261023-1213
    PlayerPhotoChanged, // foto do jogador posta/trocada pelo torneio — SPEC-20261023-1213
    TableOpened,        // mesa aberta pela inscrição (e quem mudou para ela) — SPEC-20261023-1214
    TableDeleted,       // mesa sem ninguém sentado excluída pelo organizador (dealer dela liberado) — SPEC-20261027-2133
    TimebankUsed,       // jogador usou um timebank (−1, com os segundos) — SPEC-20261029-1722; desfaz pelo histórico
    TimebankAdjusted,   // dealer/organizador deu ou tirou um timebank (+1/−1) — SPEC-20261029-1722; desfaz pelo histórico
    TournamentValuesChanged, // valores do torneio (buy-in, rebuy, add-on, staff, ranking, bounty) mudaram com o torneio
                             // valendo e o devido de cada jogador foi recalculado — SPEC-20261103-1927
    PlayerLinked,           // pedido "sou eu" aprovado: jogador vinculado à conta (e-mail copiado ou mantido) — SPEC-20261108-1632
    PlayerLinkDeclined,     // pedido "sou eu" recusado pelo organizador — SPEC-20261108-1632
    PlayerUnlinked,         // vínculo jogador ↔ conta desfeito pelo organizador ou pelo Admin — SPEC-20261108-1632
    BlindLevelsUpdated      // níveis de blinds do torneio regravados (aba Blinds do painel ou Mais › Blinds do terminal,
                            // inclusive pelo dealer por QR) — SPEC-20261202-1956; sem desfazer (delete-all-recreate)
}

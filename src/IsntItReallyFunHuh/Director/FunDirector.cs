using System.Collections.Generic;
using System.Linq;
using IsntItReallyFunHuh.Config;
using IsntItReallyFunHuh.Core;
using Photon.Pun;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IsntItReallyFunHuh.Director;

/// <summary>Picks a random target and a random prank on a timer. The house always wins.</summary>
internal sealed class FunDirector
{
    private float _nextAt;

    public float SecondsLeft => _nextAt <= 0f ? 0f : Mathf.Max(0f, _nextAt - Time.unscaledTime);

    public void ResetTimer()
    {
        _nextAt = 0f;
    }

    public void Tick(PrankRunner runner)
    {
        var settings = Plugin.Settings;

        if (!settings.DirectorEnabled.Value)
        {
            _nextAt = 0f;
            return;
        }

        if (!PhotonNetwork.InRoom || LoadingScreenHandler.loading)
        {
            return;
        }

        if (_nextAt <= 0f)
        {
            Schedule(settings);
            return;
        }

        if (Time.unscaledTime >= _nextAt)
        {
            Fire(runner);
        }
    }

    public void FireNow()
    {
        Fire(Plugin.Runner);
    }

    private void Fire(PrankRunner runner)
    {
        var settings = Plugin.Settings;

        List<Character> players = PlayerRegistry.Players();

        if (!settings.DirectorTargetsMe.Value)
        {
            players.Remove(Character.localCharacter);
        }

        if (players.Count == 0)
        {
            Schedule(settings);
            return;
        }

        List<Prank> pool = PrankCatalog.All
            .Where(p => p.DirectorSafe && p.Available && !p.Global &&
                        (settings.DirectorUseNastyPranks.Value || !p.Nasty))
            .ToList();

        if (pool.Count == 0)
        {
            Schedule(settings);
            return;
        }

        Prank prank = pool[Random.Range(0, pool.Count)];
        Character target = players[Random.Range(0, players.Count)];

        runner.Run(prank, new List<Character> { target }, Random.Range(0.4f, 0.85f));

        Schedule(settings);
    }

    private void Schedule(ModConfig settings)
    {
        float interval = Mathf.Max(15f, settings.DirectorInterval.Value);
        _nextAt = Time.unscaledTime + interval * Random.Range(0.65f, 1.35f);
    }
}


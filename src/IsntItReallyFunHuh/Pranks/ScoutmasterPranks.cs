using Photon.Pun;
using UnityEngine;

namespace IsntItReallyFunHuh.Pranks;

internal static class ScoutmasterPranks
{
    /// <summary>Sends the Scoutmaster after a specific scout, ignoring his usual target picking rules.</summary>
    public static void Hunt(Character target, float amount)
    {
        if (!Scoutmaster.GetPrimaryScoutmaster(out Scoutmaster scoutmaster) || scoutmaster == null)
        {
            return;
        }

        PhotonView? view = scoutmaster.GetComponent<PhotonView>();
        if (view == null)
        {
            return;
        }

        float seconds = PrankMath.Scale(amount, 30f, 180f);
        view.RPC("RPCA_SetCurrentTarget", RpcTarget.All, target.photonView.ViewID, seconds);
    }

    public static void CallOff(Character target, float amount)
    {
        if (!Scoutmaster.GetPrimaryScoutmaster(out Scoutmaster scoutmaster) || scoutmaster == null)
        {
            return;
        }

        PhotonView? view = scoutmaster.GetComponent<PhotonView>();
        view?.RPC("RPCA_SetCurrentTarget", RpcTarget.All, -1, 0f);
    }
}

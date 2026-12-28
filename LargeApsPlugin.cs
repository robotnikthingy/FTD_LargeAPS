using System;
using BrilliantSkies.Modding;
using FtdModApi;

namespace LargeAPS
{
    /// <summary>
    /// Raises the largest APS gauge from 500 mm to 1000 mm. FtdModApi does the patching; this mod only asks for it.
    /// </summary>
    public class LargeApsPlugin : GamePlugin
    {
        // Names this mod in FtdModApi's logs, reports and settings window.
        private const string ModId = "LargeAPS";

        private const float MaxGaugeMm = 1000f;

        public string name => ModId;

        public Version version => new Version(0, 1, 0);

        // The game calls this once, before it loads any blocks or designs. "depends" in plugin.json makes it load
        // FtdModApi first.
        public void OnLoad()
        {
            // Throws if the installed API is too old. The game then lists this mod as failed.
            FtdApi.Require(new Version(0, 30, 0), ModId);

            // A game update can break the API's gauge patches. The API then turns the feature off, and so do we.
            if (!Features.IsAvailable(Features.ApsGaugeCap))
            {
                FtdApi.GetLog(ModId).Warning(
                    "The gauge cap can't be raised on this game version, so APS guns stay at 500 mm. Don't re-save designs with larger guns. "
                    + Features.Get(Features.ApsGaugeCap)?.Detail);
                return;
            }

            // If several mods ask, the highest request wins. The API logs the request itself.
            ApsGauge.RequestMaxGauge(ModId, MaxGaugeMm);
        }

        // Part of the game's interface, but the game never calls it.
        public void OnSave() { }
    }
}

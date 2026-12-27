using CampCheck.Game.Tradeskills;

namespace CampCheck.Diagnostics;

internal static class ForageChecks
{
    private sealed class Rolls(params int[] values) : Random
    {
        private int _i;
        public override int Next(int maxValue) => Next(0,maxValue);
        public override int Next(int minValue,int maxValue)
        {
            int n = values[_i++];
            return n>=minValue && n<maxValue ? n : throw new Exception("Invalid check roll");
        }
    }
    internal static void Run()
    {
        var data = Forage.Load();
        if (data.Gather("GFAYDARK",200,new Rolls(199,0)).Item != 13044
            || data.Gather("gfaydark",0,new Rolls(0)).Item != null
            || data.Gather("absent",200,new Rolls(0)).Item != null
            || data.Cast("oot",0,new Rolls(20,260,99)).Outcome != FindOutcome.BrokenPole
            || data.Cast("oot",0,new Rolls(20,1,0)).Item != 13019
            || data.Eligible("oot",49,true,1).Any(r=>r.Item==19113)
            || data.Eligible("oot",50,true,0).Any(r=>r.Item==19113)
            || !data.Eligible("oot",50,true,1).Any(r=>r.Item==19113))
            throw new Exception("Gathering rules");
    }
}

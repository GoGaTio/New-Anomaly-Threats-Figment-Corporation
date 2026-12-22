using RimWorld;
using System;
using System.Collections.Generic;
using Verse;

namespace NAT
{
    public class FigmentCorporationTrackerDef : EntityTrackerDef
    {
        public class Buyable
        {
            public ThingDef thingDef;

            public float cost;
        }

        public List<Buyable> buyableItems = new List<Buyable>();
    }

    public class FigmentCorporationTracker : EntityTracker
    {
        public FigmentCorporationTrackerDef Def => (FigmentCorporationTrackerDef)def;
    }
}

using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace NAT
{
    public class HediffCompProperties_DisruptInvisibility : HediffCompProperties
    {
        public float disruptionRange;

        public HediffCompProperties_DisruptInvisibility()
        {
            compClass = typeof(HediffComp_DisruptInvisibility);
        }
    }
    public class HediffComp_DisruptInvisibility : HediffComp
    {
        public HediffCompProperties_DisruptInvisibility Props => (HediffCompProperties_DisruptInvisibility)props;

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (parent.pawn.IsHashIntervalTick(7))
            {
                foreach (Pawn item in parent.pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Pawn))
                {
                    TryDisruptInvisibility(item);
                }
            }
        }

        private bool TryDisruptInvisibility(Pawn pawn)
        {
            if (pawn.Faction == parent.pawn.Faction)
            {
                return false;
            }
            if (!parent.pawn.Position.InHorDistOf(pawn.Position, Props.disruptionRange))
            {
                return false;
            }
            HediffComp_Invisibility comp = pawn.GetInvisibilityComp();
            if (comp == null)
            {
                return false;
            }
            if(GenSight.LineOfSightToThing(pawn.Position, parent.pawn, pawn.Map))
            {
                comp.DisruptInvisibility();
                return true;
            }
            return false;
        }
    }
}

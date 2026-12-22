using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using UnityEngine;

namespace NAT
{
    public class HediffCompProperties_CorporationChip : HediffCompProperties
    {
        public HediffCompProperties_CorporationChip()
        {
            compClass = typeof(HediffComp_CorporationChip);
        }
    }
    public class HediffComp_CorporationChip : HediffComp
    {
        public HediffCompProperties_CorporationChip Props => (HediffCompProperties_CorporationChip)props;

        public override void Notify_PawnPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.Notify_PawnPostApplyDamage(dinfo, totalDamageDealt);
            if (dinfo.Instigator == null)
            {
                return;
            }
            Pawn victim = parent.pawn;
            if (victim.Faction?.def != NATFCDefOf.NAT_FigmentCorporation)
            {
                return;
            }
            Pawn pawn = dinfo.Instigator as Pawn;
            if (dinfo.Instigator.Faction != null && dinfo.Def.ExternalViolenceFor(victim) && !victim.Faction.HostileTo(dinfo.Instigator.Faction))
            {
                if (!victim.InAggroMentalState && (pawn == null || !pawn.InAggroMentalState) && (!victim.InMentalState || !victim.MentalStateDef.IsExtreme || victim.MentalStateDef.category != MentalStateCategory.Malicious || victim.Faction.PlayerRelationKind != FactionRelationKind.Ally) && (dinfo.Instigator.Faction != Faction.OfPlayer || (!PrisonBreakUtility.IsPrisonBreaking(victim) && !victim.IsQuestHelper())) && (pawn == null || !SlaveRebellionUtility.IsRebelling(pawn)) && dinfo.Instigator.Faction == Faction.OfPlayer && !IsMutuallyHostileCrossfire(dinfo) && !victim.IsSlaveOfColony)
                {
                    float num = Mathf.Min(100f, dinfo.Amount);
                    int goodwillChange = (int)(-1.3f * num);
                    //OfPlayer.TryAffectGoodwillWith(this, goodwillChange, canSendMessage: true, !temporary, HistoryEventDefOf.AttackedMember, member);
                }
            }
        }

        private bool IsMutuallyHostileCrossfire(DamageInfo dinfo)
        {
            if (dinfo.Instigator != null && dinfo.IntendedTarget != null)
            {
                if (!dinfo.IntendedTarget.HostileTo(dinfo.Instigator) || !dinfo.IntendedTarget.HostileTo(parent.pawn.Faction))
                {
                    if (dinfo.IntendedTarget.Faction.HostileTo(dinfo.Instigator.Faction))
                    {
                        return dinfo.IntendedTarget.Faction.HostileTo(parent.pawn.Faction);
                    }
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}

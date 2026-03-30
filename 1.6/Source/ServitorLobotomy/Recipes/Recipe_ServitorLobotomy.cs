using System;
using System.Collections.Generic;
using Verse;
using RimWorld;

namespace ServitorLobotomy
{
    public class Recipe_ServitorLobotomy : Recipe_InstallImplant
    {
        public override void ApplyOnPawn(
            Pawn patient,
            BodyPartRecord part,
            Pawn surgeon,
            List<Thing> ingredients,
            Bill bill)
        {
            if (surgeon != null)
            {
                bool surgeryFailed = CheckSurgeryFail(surgeon, patient, ingredients, part, bill);
                IsSLInstallViolation(patient, part, surgeon, surgeryFailed);
                if (surgeryFailed) return;
                
                TaleRecorder.RecordTale(TaleDefOf.DidSurgery, (object)surgeon, (object)patient);
                
                TryRemoveHediff(patient);
                
                if (recipe.addsHediff != null)
                {
                    patient.health.AddHediff(recipe.addsHediff, part);
                }

                if (!patient.Dead)
                {
                    AlmostRecruitPawn(patient);
                }
            }
            else
            {
                // Surgery not being performed (likely pawn generation)
                // Just add the hediff without the recruitment effects
                if (recipe.addsHediff != null)
                {
                    patient.health.AddHediff(recipe.addsHediff, part);
                }
            }
        }

        private void IsSLInstallViolation(Pawn patient, BodyPartRecord part, Pawn surgeon, bool surgeryFailed)
        {
            if (!IsViolationOnPawn(patient, part, Faction.OfPlayer)) return;

            Log.Message("Reporting installation violation for patient: " + patient.Name);

            if (!surgeryFailed)
            {
                ReportViolation(patient, surgeon, patient.HomeFaction, -200);
                return;
            }
            ReportViolation(patient, surgeon, patient.HomeFaction, -125);
        }

        private void TryRemoveHediff(Pawn patient)
        {
            if (recipe.removesHediff == null) return;
            
            Hediff hediffToRemove = patient.health.hediffSet.GetFirstHediffOfDef(recipe.removesHediff);
            if (hediffToRemove != null)
            {
                patient.health.RemoveHediff(hediffToRemove);
            }
        }

        private void AlmostRecruitPawn(Pawn patient)
        {
            Log.Message("Resistance and will of " + patient.Name + " reduced by surgery");
            
            if (patient.guest != null)
            {
                if (!patient.guest.Recruitable)
                {
                    string label = recipe.addsHediff?.label ?? "surgery";
                    var loyaltyMessage = $"{patient.Name}'s Unwavering Loyalty has been removed due to {label}.";
                    patient.guest.Recruitable = true;
                    Log.Message(loyaltyMessage);
                    Messages.Message(loyaltyMessage, MessageTypeDefOf.PositiveEvent);
                }

                if (patient.guest.resistance > 0)
                {
                    patient.guest.resistance = 0;
                }

                if (patient.guest.will > 0)
                {
                    patient.guest.will = 0;
                }
            }
        }
    }
}

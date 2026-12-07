using Hl7.Fhir.Model;

namespace GaTech.Chai.Vrdr
{
    /// <summary>
    /// Class with Observation extensions for VrdrAutopsyPerformedIndicatorProfile
    /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-autopsy-performed-indicator
    /// </summary>
    public static class VrdrAutopsyPerformedIndicatorExtensions
    {
        public static VrdrAutopsyPerformedIndicator VrdrAutopsyPerformedIndicator(this Observation observation)
        {
            return new VrdrAutopsyPerformedIndicator(observation);
        }
    }
}

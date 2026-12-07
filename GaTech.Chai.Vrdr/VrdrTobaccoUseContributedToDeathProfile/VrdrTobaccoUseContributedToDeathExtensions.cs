using Hl7.Fhir.Model;

namespace GaTech.Chai.Vrdr
{
    /// <summary>
    /// Class with Observation extensions for ObservationTobaccoUseContributedToDeathProfile
    /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-tobacco-use-contributed-to-death
    /// </summary>
    public static class VrdrTobaccoUseContributedToDeathExtensions
    {
        public static VrdrTobaccoUseContributedToDeath VrdrTobaccoUseContributedToDeath(this Observation observation)
        {
            return new VrdrTobaccoUseContributedToDeath(observation);
        }
    }
}

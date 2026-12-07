using System;
using Hl7.Fhir.Model;
using GaTech.Chai.Share;
using System.Collections.Generic;

namespace GaTech.Chai.Vrdr
{
    /// <summary>
    /// VrdrTobaccoUseContributedToDeathProfile
    /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-tobacco-use-contributed-to-death
    /// </summary>
    public class VrdrTobaccoUseContributedToDeath
    {
        readonly Observation observation;
        // readonly static Dictionary<string, Resource> resources = new();

        internal VrdrTobaccoUseContributedToDeath(Observation observation)
        {
            this.observation = observation;
        }

        /// <summary>
        /// Factory for ObservationTobaccoUseContributedToDeathProfile
        /// http://hl7.org/fhir/us/mdi/StructureDefinition/Observation-tobacco-use-contributed-to-death
        /// </summary>
        public static Observation Create()
        {
            // clear static resource container.
            // resources.Clear();

            var observation = new Observation();
            observation.VrdrTobaccoUseContributedToDeath().AddProfile();
            observation.Status = ObservationStatus.Final;
            observation.Code = new CodeableConcept("http://loinc.org", "69443-0", "Did tobacco use contribute to death", null);

            return observation;
        }

        /// <summary>
        /// Factory for VrdrTobaccoUseContributedToDeathProfile with Patient
        /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-tobacco-use-contributed-to-death
        /// </summary>
        public static Observation Create(Patient subject)
        {
            // clear static resource container.
            // resources.Clear();

            var observation = new Observation();

            observation.VrdrTobaccoUseContributedToDeath().AddProfile();
            observation.Status = ObservationStatus.Final;
            observation.Code = new CodeableConcept("http://loinc.org", "69443-0", "Did tobacco use contribute to death", null);
            observation.VrdrTobaccoUseContributedToDeath().SubjectAsResource = subject;

            return observation;
        }

        /// <summary>
        /// The official URL for the VrdrTobaccoUseContributedToDeathProfile, used to assert conformance.
        /// </summary>
        public const string ProfileUrl = "http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-tobacco-use-contributed-to-death";

        /// <summary>
        /// Set profile for VrdrTobaccoUseContributedToDeathProfile
        /// </summary>
        public void AddProfile()
        {
            this.observation.AddProfile(ProfileUrl);
        }

        /// <summary>
        /// Clear profile for VrdrTobaccoUseContributedToDeathProfile
        /// </summary>
        public void RemoveProfile()
        {
            this.observation.RemoveProfile(ProfileUrl);
        }

        /// <summary>
        /// setting subject reference and store the resource for future use
        /// </summary>
        public Patient SubjectAsResource
        {
            get
            {
                Resource value;
                Record.GetResources().TryGetValue(this.observation.Subject.Reference, out value);

                return (Patient)value;
            }
            set
            {
                this.observation.Subject = value.AsReference();
                Record.GetResources()[value.AsReference().Reference] = value;
            }
        }

        /// <summary>
        /// setting or getting valueCodeableConcept
        /// </summary>
        public CodeableConcept Value
        {
            get
            {
                return this.observation.Value as CodeableConcept;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Value cannot be null");
                }
                
                if (!VrdrContributoryTobaccoUseVs.Yes.CodingExist(value) &&
                    !VrdrContributoryTobaccoUseVs.No.CodingExist(value) &&
                    !VrdrContributoryTobaccoUseVs.Probably.CodingExist(value) &&
                    !VrdrContributoryTobaccoUseVs.Unknown.CodingExist(value) &&
                    !VrdrContributoryTobaccoUseVs.NotAsked.CodingExist(value))
                {
                    throw new Exception($"Value '{value.Coding[0].Code}' is not a valid code in the Contributory Tobacco Use ValueSet.");
                }
                this.observation.Value = value;
            }
        }

        // public Dictionary<String, Resource> GetReferencedResources()
        // {
        //     return resources;
        // }
    }
}

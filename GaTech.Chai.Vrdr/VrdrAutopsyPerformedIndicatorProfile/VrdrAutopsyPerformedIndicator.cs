using System;
using Hl7.Fhir.Model;
using GaTech.Chai.Share;
using static GaTech.Chai.Vrcl.VrclCodeSystemsValueSets;

namespace GaTech.Chai.Vrdr
{
    /// <summary>
    /// VrdrAutopsyPerformedIndicatorProfile
    /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-autopsy-performed-indicator
    /// </summary>
    public class VrdrAutopsyPerformedIndicator
    {
        readonly Observation observation;

        internal VrdrAutopsyPerformedIndicator(Observation observation)
        {
            this.observation = observation;
        }

        /// <summary>
        /// Factory for VrdrAutopsyPerformedIndicatorProfile
        /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-autopsy-performed-indicator
        /// </summary>
        public static Observation Create()
        {
            var observation = new Observation();

            observation.VrdrAutopsyPerformedIndicator().AddProfile();
            observation.VrdrAutopsyPerformedIndicator().AddFixedValues();

            return observation;
        }

        /// <summary>
        /// Factory for VrdrAutopsyPerformedIndicatorProfile with Subject
        /// http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-autopsy-performed-indicator
        /// </summary>
        public static Observation Create(Patient subject)
        {
            var observation = new Observation();

            observation.VrdrAutopsyPerformedIndicator().AddProfile();
            observation.VrdrAutopsyPerformedIndicator().AddFixedValues();
            observation.VrdrAutopsyPerformedIndicator().SubjectAsResource = subject;

            return observation;
        }

        public void AddFixedValues()
        {
            observation.Code = new CodeableConcept("http://loinc.org", "85699-7", "Autopsy was performed", null);
        }

        /// <summary>
        /// The official URL for the VrdrAutopsyPerformedIndicatorProfile, used to assert conformance.
        /// </summary>
        public const string ProfileUrl = "http://hl7.org/fhir/us/vrdr/StructureDefinition/vrdr-autopsy-performed-indicator";

        /// <summary>
        /// Set profile for VrdrAutopsyPerformedIndicatorProfile
        /// </summary>
        public void AddProfile()
        {
            this.observation.AddProfile(ProfileUrl);
        }

        /// <summary>
        /// Clear profile for VrdrAutopsyPerformedIndicatorProfile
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

                if (!VrclValueSetYesNoUnknownVr.Yes.CodingExist(value) &&
                    !VrclValueSetYesNoUnknownVr.No.CodingExist(value) &&
                    !VrclValueSetYesNoUnknownVr.Unknown.CodingExist(value))
                {
                    throw new ArgumentException("Value must be one of the following: Yes, No, Unknown", nameof(value));
                }

                this.observation.Value = value;
            }
        }

        /// <summary>
        /// setting or getting component value for Autopsy Result Available
        /// </summary>
        /// <returns></returns>
        public CodeableConcept AutopsyResultAvailable
        {
            get
            {
                Observation.ComponentComponent component = this.observation.Component.GetComponent("http://loinc.org", "69436-4");
                return component?.Value as CodeableConcept;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Value cannot be null");
                }

                if (!VrclValueSetYesNoUnknownNotApplicableVr.Yes.CodingExist(value) &&
                    !VrclValueSetYesNoUnknownNotApplicableVr.No.CodingExist(value) &&
                    !VrclValueSetYesNoUnknownNotApplicableVr.Unknown.CodingExist(value) &&
                    !VrclValueSetYesNoUnknownNotApplicableVr.NotApplicable.CodingExist(value))
                {
                    throw new ArgumentException("Value must be one of the following: Yes, No, Unknown, Not Applicable", nameof(value));
                }
                
                Observation.ComponentComponent component = this.observation.Component.GetOrAddComponent("http://loinc.org", "69436-4", null);
                component.Value = value;
            }
        }
    }
}

using CvBuilder.Domain.Enums;

namespace CvBuilder.Domain.Entities
{
    // Step 1: Represents one section inside a CV (e.g., PersonalInfo, Experience, Education).
    // Content is stored as a JSON string with the following structures:
    // - PersonalInfo: { "FullName": "", "Email": "", "Phone": "", "Address": "", "Summary": "" }
    // - Experience: [{ "JobTitle": "", "Company": "", "StartDate": "", "EndDate": "", "Description": "" }]
    // - Education: [{ "Degree": "", "Institution": "", "Year": "", "Description": "" }]
    // - Skills: [{ "Name": "", "Level": "" }]
    // - Projects: [{ "Name": "", "Description": "", "Link": "" }]
    // - Certifications: [{ "Name": "", "Issuer": "", "Year": "" }]
    // - Languages: [{ "Name": "", "Proficiency": "" }]
    // - Custom: { "Heading": "", "Body": "" }
    public class CvSection
    {
        public int Id { get; set; }

        // Foreign key to Cv
        public int CvId { get; set; }

        public SectionType SectionType { get; set; }

        // Controls the order in which sections appear on the CV
        public int DisplayOrder { get; set; }

        // Allows hiding a section without deleting its data
        public bool IsVisible { get; set; } = true;

        // JSON string matching the structures listed in the class comment above
        public string Content { get; set; } = "{}";

        // Navigation property
        public Cv? Cv { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Infragistics.Samples
{
    /// <summary>
    /// One row of the team directory. Grid Lite serializes every public property to the browser with
    /// its C# name, so the values the cell templates display are computed here once.
    /// </summary>
    public record TeamMember(
        int Id,
        string FirstName,
        string LastName,
        string Department,
        string EmploymentType,
        int Satisfaction,
        DateOnly Registered,
        bool Active,
        string Location,
        string Photo)
    {
        public string Name => $"{FirstName} {LastName}";

        public string Email => $"{FirstName}.{LastName}@example.com".ToLowerInvariant();

        // The Registered column's value, so its filter matches what is displayed ("Mar", "2026").
        // events.js sorts it by date, which relies on this exact format.
        public string RegisteredLabel => Registered.ToString("MMM d, yyyy", CultureInfo.InvariantCulture);

        // A copy of Department for a hidden column: the department chips filter on it, so they stay
        // independent of the Department column's own filter in the filter row.
        public string QuickFilterDepartment => Department;
    }

    public record DepartmentOption(string Name, int Count);

    public static class TeamDirectoryData
    {
        public static readonly string[] Departments = { "Engineering", "Finance", "Marketing", "Sales" };

        private static readonly (string First, string Last, string Department, string Type, int Satisfaction, string Registered, bool Active, string Location, string Photo)[] Seed =
        {
            ("Ivy", "Thomas", "Marketing", "Full-time", 1, "2025-10-24", true, "New York, US", "women/01"),
            ("Alice", "Anderson", "Sales", "Part-time", 1, "2026-03-30", false, "London, UK", "women/02"),
            ("Ivy", "Williams", "Engineering", "Part-time", 0, "2026-06-03", true, "Berlin, DE", "women/03"),
            ("Diana", "Johnson", "Marketing", "Full-time", 3, "2026-08-27", true, "Toronto, CA", "women/04"),
            ("Quinn", "Smith", "Finance", "Contract", 2, "2026-03-11", false, "Sofia, BG", "women/05"),
            ("John", "Moore", "Engineering", "Full-time", 5, "2025-10-23", true, "Singapore, SG", "men/01"),
            ("Rachel", "Brown", "Engineering", "Contract", 2, "2026-08-02", true, "London, UK", "women/06"),
            ("Jane", "Taylor", "Marketing", "Contract", 4, "2025-11-30", false, "New York, US", "women/07"),
            ("Quinn", "Garcia", "Sales", "Contract", 2, "2026-01-26", true, "Toronto, CA", "men/02"),
            ("Peter", "Taylor", "Sales", "Full-time", 1, "2026-10-03", true, "Berlin, DE", "men/03"),
            ("Jane", "Jackson", "Finance", "Full-time", 4, "2026-08-08", false, "New York, US", "women/08"),
            ("Diana", "Smith", "Marketing", "Part-time", 5, "2026-03-06", true, "Sofia, BG", "women/09"),
            ("Noah", "Harris", "Sales", "Full-time", 2, "2025-12-13", true, "Singapore, SG", "men/04"),
            ("Grace", "Wilson", "Finance", "Full-time", 3, "2025-11-23", true, "London, UK", "women/10"),
            ("Bob", "Taylor", "Marketing", "Part-time", 3, "2025-12-04", false, "Toronto, CA", "men/05"),
            ("John", "White", "Finance", "Full-time", 3, "2025-10-28", true, "New York, US", "men/06"),
            ("Charlie", "White", "Sales", "Part-time", 3, "2025-12-23", true, "Berlin, DE", "men/07"),
            ("Bob", "Thomas", "Finance", "Contract", 4, "2026-03-14", true, "Sofia, BG", "men/08"),
            ("John", "Jones", "Finance", "Contract", 0, "2026-10-15", false, "London, UK", "men/09"),
            ("Grace", "Jones", "Engineering", "Full-time", 0, "2026-10-10", true, "Singapore, SG", "women/11"),
            ("John", "Wilson", "Engineering", "Full-time", 5, "2025-11-28", true, "New York, US", "men/10"),
            ("Maya", "Patel", "Engineering", "Full-time", 4, "2026-02-17", true, "Singapore, SG", "women/12"),
            ("Liam", "Nguyen", "Engineering", "Contract", 3, "2026-05-21", true, "Toronto, CA", "men/11"),
            ("Sofia", "Rossi", "Marketing", "Full-time", 5, "2026-01-09", true, "Berlin, DE", "women/13"),
            ("Ethan", "Clark", "Sales", "Full-time", 2, "2026-07-14", false, "New York, US", "men/12"),
            ("Olivia", "Martinez", "Finance", "Part-time", 4, "2026-04-02", true, "London, UK", "women/14"),
            ("Lucas", "Kim", "Engineering", "Full-time", 3, "2025-12-30", true, "Sofia, BG", "men/13"),
            ("Amara", "Okafor", "Sales", "Full-time", 5, "2026-06-25", true, "London, UK", "women/15"),
            ("Mateo", "Lopez", "Marketing", "Contract", 2, "2026-09-18", true, "Toronto, CA", "men/14"),
            ("Hannah", "Becker", "Finance", "Full-time", 3, "2026-02-03", false, "Berlin, DE", "women/16"),
            ("Ravi", "Shah", "Engineering", "Part-time", 4, "2026-08-19", true, "Singapore, SG", "men/15"),
            ("Chloe", "Dubois", "Marketing", "Full-time", 1, "2025-11-07", true, "Sofia, BG", "women/17"),
            ("Daniel", "Cohen", "Sales", "Contract", 3, "2026-03-22", true, "New York, US", "men/16"),
            ("Aisha", "Rahman", "Engineering", "Full-time", 5, "2026-05-05", true, "London, UK", "women/18"),
            ("Tom", "Fischer", "Finance", "Contract", 2, "2026-07-30", false, "Berlin, DE", "men/17"),
            ("Emma", "Larsen", "Sales", "Part-time", 4, "2026-01-17", true, "Sofia, BG", "women/19"),
        };

        public static List<TeamMember> CreateMembers()
        {
            return Seed
                .Select((p, index) => new TeamMember(
                    Id: index + 1,
                    FirstName: p.First,
                    LastName: p.Last,
                    Department: p.Department,
                    EmploymentType: p.Type,
                    Satisfaction: p.Satisfaction,
                    Registered: DateOnly.ParseExact(p.Registered, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Active: p.Active,
                    Location: p.Location,
                    Photo: $"https://dl.infragistics.com/x/img/people/{p.Photo}.png"))
                .ToList();
        }

        public static List<DepartmentOption> CreateDepartmentOptions(IReadOnlyCollection<TeamMember> members)
        {
            return Departments
                .Select(department => new DepartmentOption(department, members.Count(m => m.Department == department)))
                .ToList();
        }
    }
}

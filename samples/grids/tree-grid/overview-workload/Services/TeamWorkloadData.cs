using System;
using System.Collections.Generic;

namespace Infragistics.Samples
{
    // A company's workload this week: 11 departments, 22 teams and 61 members (all names and numbers are invented).
    // Members hold their own numbers; the totals of teams and departments are left to updateTotals() in wwwroot/events.js.
    public class WorkloadItem
    {
        public int ID { get; set; }
        /// <summary>The ID of the team or department above, or -1 for a department.</summary>
        public int ParentID { get; set; }
        public string Name { get; set; }
        /// <summary>A member's job title.</summary>
        public string Role { get; set; }
        /// <summary>A member's avatar.</summary>
        public string Photo { get; set; }
        /// <summary>The icon of a department or team.</summary>
        public string Icon { get; set; }
        /// <summary>For example "Atlas, Nova".</summary>
        public string Projects { get; set; }
        public bool Remote { get; set; }
        /// <summary>A member's or team's city, or a department's cities.</summary>
        public string Location { get; set; }
        /// <summary>The hours worked in each of the last 12 weeks, this week last.</summary>
        public int[] WeeklyHours { get; set; }
        // A member's own values; updateTotals() sums them up for teams and departments.
        /// <summary>Hours planned this week.</summary>
        public int Allocated { get; set; }
        /// <summary>Hours available each week.</summary>
        public int Capacity { get; set; }
        public int Tasks { get; set; }
        /// <summary>0 to 5, in halves; a team's and a department's is the mean of their members'.</summary>
        public double Performance { get; set; }
        // Set by updateTotals() on every row.
        /// <summary>The allocated hours as a percent of the capacity.</summary>
        public int Workload { get; set; }
        /// <summary>"Available", "At capacity" or "Overloaded".</summary>
        public string Status { get; set; }
        /// <summary>"4 members" for a team, "3 teams · 11 members" for a department.</summary>
        public string Details { get; set; }
    }

    public class TeamWorkloadData : List<WorkloadItem>
    {
        public TeamWorkloadData()
        {
            Add(new WorkloadItem()
            {
                ID = 1,
                ParentID = -1,
                Name = "Engineering",
                Icon = "terminal",
                Projects = "Atlas, Nova",
                Remote = false,
                Location = "Berlin, Sofia",
                WeeklyHours = new[] { 189, 441, 294, 441, 147, 420, 336, 399, 147, 63, 84, 231 }
            });
            Add(new WorkloadItem()
            {
                ID = 2,
                ParentID = 1,
                Name = "Backend",
                Icon = "database",
                Projects = "Atlas, Nova",
                Remote = false,
                Location = "Berlin",
                WeeklyHours = new[] { 56, 70, 42, 63, 98, 91, 70, 35, 70, 154, 119, 105 }
            });
            Add(new WorkloadItem()
            {
                ID = 3,
                ParentID = 2,
                Name = "Daniel Okoye",
                Role = "Senior Backend Engineer",
                Photo = TeamWorkloadImages.Avatar01,
                Projects = "Atlas, Nova",
                Remote = false,
                Location = "Berlin",
                Allocated = 46,
                Capacity = 40,
                Tasks = 9,
                Performance = 4.5,
                WeeklyHours = new[] { 12, 40, 38, 34, 40, 54, 52, 22, 24, 32, 60, 46 }
            });
            Add(new WorkloadItem()
            {
                ID = 4,
                ParentID = 2,
                Name = "Priya Raman",
                Role = "Backend Engineer",
                Photo = TeamWorkloadImages.Avatar02,
                Projects = "Atlas",
                Remote = false,
                Location = "Berlin",
                Allocated = 37,
                Capacity = 40,
                Tasks = 7,
                Performance = 3.5,
                WeeklyHours = new[] { 52, 60, 12, 46, 50, 26, 28, 32, 24, 16, 28, 38 }
            });
            Add(new WorkloadItem()
            {
                ID = 5,
                ParentID = 2,
                Name = "Lukas Meyer",
                Role = "DevOps Engineer",
                Photo = TeamWorkloadImages.Avatar03,
                Projects = "Nova",
                Remote = true,
                Location = "Munich",
                Allocated = 20,
                Capacity = 40,
                Tasks = 5,
                Performance = 2.5,
                WeeklyHours = new[] { 28, 16, 22, 6, 40, 34, 38, 28, 16, 36, 34, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 6,
                ParentID = 2,
                Name = "Hana Sato",
                Role = "Backend Engineer",
                Photo = TeamWorkloadImages.Avatar04,
                Projects = "Atlas",
                Remote = true,
                Location = "Berlin",
                Allocated = 5,
                Capacity = 20,
                Tasks = 3,
                Performance = 1.5,
                WeeklyHours = new[] { 5, 7, 2, 3, 2, 4, 5, 9, 4, 6, 3, 5 }
            });
            Add(new WorkloadItem()
            {
                ID = 7,
                ParentID = 1,
                Name = "Frontend",
                Icon = "web",
                Projects = "Nova, Orbit",
                Remote = true,
                Location = "Sofia",
                WeeklyHours = new[] { 72, 24, 96, 112, 72, 160, 32, 40, 88, 72, 136, 96 }
            });
            Add(new WorkloadItem()
            {
                ID = 8,
                ParentID = 7,
                Name = "Marta Kowalska",
                Role = "Frontend Lead",
                Photo = TeamWorkloadImages.Avatar05,
                Projects = "Nova, Orbit",
                Remote = false,
                Location = "Sofia",
                Allocated = 34,
                Capacity = 40,
                Tasks = 8,
                Performance = 4.5,
                WeeklyHours = new[] { 16, 26, 60, 50, 34, 24, 40, 22, 30, 10, 16, 34 }
            });
            Add(new WorkloadItem()
            {
                ID = 9,
                ParentID = 7,
                Name = "Jonas Lindberg",
                Role = "Frontend Engineer",
                Photo = TeamWorkloadImages.Avatar06,
                Projects = "Orbit",
                Remote = false,
                Location = "Sofia",
                Allocated = 26,
                Capacity = 40,
                Tasks = 6,
                Performance = 4,
                WeeklyHours = new[] { 6, 38, 26, 10, 38, 44, 14, 28, 28, 42, 32, 26 }
            });
            Add(new WorkloadItem()
            {
                ID = 10,
                ParentID = 7,
                Name = "Aisha Bello",
                Role = "Frontend Engineer",
                Photo = TeamWorkloadImages.Avatar07,
                Projects = "Nova",
                Remote = true,
                Location = "Plovdiv",
                Allocated = 20,
                Capacity = 40,
                Tasks = 5,
                Performance = 3,
                WeeklyHours = new[] { 34, 8, 38, 16, 36, 14, 32, 30, 22, 22, 6, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 11,
                ParentID = 7,
                Name = "Tomás Rivera",
                Role = "UI Engineer",
                Photo = TeamWorkloadImages.Avatar08,
                Projects = "Orbit",
                Remote = true,
                Location = "Lisbon",
                Allocated = 13,
                Capacity = 40,
                Tasks = 3,
                Performance = 2.5,
                WeeklyHours = new[] { 18, 12, 12, 18, 4, 22, 10, 26, 16, 8, 14, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 12,
                ParentID = 1,
                Name = "QA",
                Icon = "bug_report",
                Projects = "Atlas, Orbit",
                Remote = false,
                Location = "Sofia",
                WeeklyHours = new[] { 30, 48, 54, 54, 18, 24, 54, 12, 36, 60, 54, 30 }
            });
            Add(new WorkloadItem()
            {
                ID = 13,
                ParentID = 12,
                Name = "Kalina Ivanova",
                Role = "QA Lead",
                Photo = TeamWorkloadImages.Avatar09,
                Projects = "Atlas, Orbit",
                Remote = false,
                Location = "Sofia",
                Allocated = 14,
                Capacity = 40,
                Tasks = 6,
                Performance = 2.5,
                WeeklyHours = new[] { 6, 12, 4, 28, 22, 8, 14, 26, 28, 28, 10, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 14,
                ParentID = 12,
                Name = "Boris Nikolov",
                Role = "QA Engineer",
                Photo = TeamWorkloadImages.Avatar10,
                Projects = "Atlas",
                Remote = false,
                Location = "Sofia",
                Allocated = 10,
                Capacity = 40,
                Tasks = 5,
                Performance = 2,
                WeeklyHours = new[] { 20, 16, 10, 6, 20, 14, 4, 4, 4, 14, 14, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 15,
                ParentID = 12,
                Name = "Asen Kolev",
                Role = "Test Automation Engineer",
                Photo = TeamWorkloadImages.Avatar11,
                Projects = "Orbit",
                Remote = true,
                Location = "Plovdiv",
                Allocated = 6,
                Capacity = 40,
                Tasks = 3,
                Performance = 1.5,
                WeeklyHours = new[] { 10, 4, 4, 6, 4, 4, 8, 4, 4, 6, 4, 6 }
            });
            Add(new WorkloadItem()
            {
                ID = 16,
                ParentID = -1,
                Name = "Design",
                Icon = "shape_line",
                Projects = "Orbit, Pulse",
                Remote = false,
                Location = "Lisbon",
                WeeklyHours = new[] { 77, 48, 86, 48, 96, 163, 106, 86, 125, 134, 77, 106 }
            });
            Add(new WorkloadItem()
            {
                ID = 17,
                ParentID = 16,
                Name = "Product Design",
                Icon = "design_services",
                Projects = "Orbit, Pulse",
                Remote = false,
                Location = "Lisbon",
                WeeklyHours = new[] { 34, 78, 134, 73, 101, 50, 22, 95, 101, 67, 118, 78 }
            });
            Add(new WorkloadItem()
            {
                ID = 18,
                ParentID = 17,
                Name = "Elena Petrova",
                Role = "Lead Product Designer",
                Photo = TeamWorkloadImages.Avatar12,
                Projects = "Orbit, Pulse",
                Remote = false,
                Location = "Lisbon",
                Allocated = 42,
                Capacity = 40,
                Tasks = 8,
                Performance = 5,
                WeeklyHours = new[] { 60, 52, 26, 44, 50, 48, 38, 50, 42, 14, 18, 42 }
            });
            Add(new WorkloadItem()
            {
                ID = 19,
                ParentID = 17,
                Name = "Samuel Adeyemi",
                Role = "UX Designer",
                Photo = TeamWorkloadImages.Avatar13,
                Projects = "Orbit",
                Remote = true,
                Location = "Porto",
                Allocated = 26,
                Capacity = 40,
                Tasks = 6,
                Performance = 3.5,
                WeeklyHours = new[] { 44, 14, 44, 50, 6, 18, 12, 8, 38, 44, 34, 26 }
            });
            Add(new WorkloadItem()
            {
                ID = 20,
                ParentID = 17,
                Name = "Chloe Martin",
                Role = "UX Researcher",
                Photo = TeamWorkloadImages.Avatar14,
                Projects = "Pulse",
                Remote = false,
                Location = "Lisbon",
                Allocated = 8,
                Capacity = 32,
                Tasks = 4,
                Performance = 2,
                WeeklyHours = new[] { 11, 10, 6, 5, 5, 13, 11, 5, 11, 10, 3, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 21,
                ParentID = 16,
                Name = "Brand & Content",
                Icon = "campaign",
                Projects = "Pulse",
                Remote = true,
                Location = "Lisbon",
                WeeklyHours = new[] { 28, 48, 44, 28, 20, 16, 20, 24, 40, 16, 28, 28 }
            });
            Add(new WorkloadItem()
            {
                ID = 22,
                ParentID = 21,
                Name = "Inês Carvalho",
                Role = "Content Lead",
                Photo = TeamWorkloadImages.Avatar02,
                Projects = "Pulse",
                Remote = true,
                Location = "Lisbon",
                Allocated = 16,
                Capacity = 40,
                Tasks = 5,
                Performance = 3,
                WeeklyHours = new[] { 18, 28, 22, 16, 12, 10, 14, 16, 26, 12, 18, 16 }
            });
            Add(new WorkloadItem()
            {
                ID = 23,
                ParentID = 21,
                Name = "Marco Bianchi",
                Role = "Brand Designer",
                Photo = TeamWorkloadImages.Avatar03,
                Projects = "Pulse",
                Remote = false,
                Location = "Porto",
                Allocated = 10,
                Capacity = 40,
                Tasks = 4,
                Performance = 2,
                WeeklyHours = new[] { 10, 20, 22, 12, 8, 6, 6, 8, 14, 4, 10, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 24,
                ParentID = -1,
                Name = "Customer Success",
                Icon = "support_agent",
                Projects = "Helix, Beacon",
                Remote = true,
                Location = "Dublin",
                WeeklyHours = new[] { 84, 72, 84, 192, 144, 180, 204, 156, 192, 36, 228, 120 }
            });
            Add(new WorkloadItem()
            {
                ID = 25,
                ParentID = 24,
                Name = "Support",
                Icon = "headset_mic",
                Projects = "Helix, Beacon",
                Remote = true,
                Location = "Dublin",
                WeeklyHours = new[] { 90, 138, 138, 96, 90, 90, 48, 54, 72, 132, 84, 72 }
            });
            Add(new WorkloadItem()
            {
                ID = 26,
                ParentID = 25,
                Name = "Niamh Byrne",
                Role = "Support Lead",
                Photo = TeamWorkloadImages.Avatar15,
                Projects = "Helix, Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 42,
                Capacity = 40,
                Tasks = 8,
                Performance = 4.5,
                WeeklyHours = new[] { 30, 22, 28, 54, 48, 14, 50, 36, 34, 38, 58, 42 }
            });
            Add(new WorkloadItem()
            {
                ID = 27,
                ParentID = 25,
                Name = "Callum Reid",
                Role = "Support Specialist",
                Photo = TeamWorkloadImages.Avatar16,
                Projects = "Helix",
                Remote = true,
                Location = "Dublin",
                Allocated = 20,
                Capacity = 40,
                Tasks = 6,
                Performance = 4,
                WeeklyHours = new[] { 12, 26, 36, 10, 38, 24, 18, 30, 22, 14, 18, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 28,
                ParentID = 25,
                Name = "Ioana Marin",
                Role = "Support Specialist",
                Photo = TeamWorkloadImages.Avatar17,
                Projects = "Beacon",
                Remote = true,
                Location = "Cork",
                Allocated = 12,
                Capacity = 40,
                Tasks = 5,
                Performance = 3.5,
                WeeklyHours = new[] { 4, 24, 10, 12, 6, 4, 22, 24, 14, 4, 20, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 29,
                ParentID = 24,
                Name = "Onboarding",
                Icon = "rocket_launch",
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 84, 36, 78, 66, 36, 54, 48, 24, 54, 72, 30, 48 }
            });
            Add(new WorkloadItem()
            {
                ID = 30,
                ParentID = 29,
                Name = "Ciara O'Brien",
                Role = "Onboarding Lead",
                Photo = TeamWorkloadImages.Avatar04,
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                Allocated = 22,
                Capacity = 40,
                Tasks = 5,
                Performance = 4.5,
                WeeklyHours = new[] { 32, 14, 30, 24, 16, 22, 20, 10, 20, 28, 12, 22 }
            });
            Add(new WorkloadItem()
            {
                ID = 31,
                ParentID = 29,
                Name = "Tomasz Wójcik",
                Role = "Onboarding Specialist",
                Photo = TeamWorkloadImages.Avatar06,
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                Allocated = 14,
                Capacity = 40,
                Tasks = 4,
                Performance = 4,
                WeeklyHours = new[] { 26, 10, 24, 20, 10, 16, 14, 6, 18, 22, 8, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 32,
                ParentID = 29,
                Name = "Grace Mwangi",
                Role = "Implementation Specialist",
                Photo = TeamWorkloadImages.Avatar07,
                Projects = "Helix",
                Remote = true,
                Location = "Cork",
                Allocated = 10,
                Capacity = 40,
                Tasks = 3,
                Performance = 3.5,
                WeeklyHours = new[] { 24, 12, 22, 22, 10, 16, 14, 8, 16, 22, 10, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 33,
                ParentID = -1,
                Name = "Marketing",
                Icon = "ads_click",
                Projects = "Pulse, Beacon",
                Remote = true,
                Location = "Lisbon",
                WeeklyHours = new[] { 48, 144, 180, 36, 168, 72, 108, 204, 192, 168, 96, 120 }
            });
            Add(new WorkloadItem()
            {
                ID = 34,
                ParentID = 33,
                Name = "Growth",
                Icon = "trending_up",
                Projects = "Pulse, Beacon",
                Remote = true,
                Location = "Lisbon",
                WeeklyHours = new[] { 102, 96, 48, 132, 72, 24, 24, 60, 84, 72, 96, 66 }
            });
            Add(new WorkloadItem()
            {
                ID = 35,
                ParentID = 34,
                Name = "Beatriz Costa",
                Role = "Growth Lead",
                Photo = TeamWorkloadImages.Avatar18,
                Projects = "Pulse, Beacon",
                Remote = false,
                Location = "Lisbon",
                Allocated = 34,
                Capacity = 40,
                Tasks = 7,
                Performance = 4,
                WeeklyHours = new[] { 36, 10, 50, 18, 44, 34, 40, 38, 40, 18, 14, 34 }
            });
            Add(new WorkloadItem()
            {
                ID = 36,
                ParentID = 34,
                Name = "Rui Almeida",
                Role = "Performance Marketer",
                Photo = TeamWorkloadImages.Avatar19,
                Projects = "Pulse",
                Remote = true,
                Location = "Lisbon",
                Allocated = 20,
                Capacity = 40,
                Tasks = 5,
                Performance = 3.5,
                WeeklyHours = new[] { 18, 16, 14, 22, 36, 6, 10, 32, 28, 38, 24, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 37,
                ParentID = 34,
                Name = "Emil Novak",
                Role = "SEO Specialist",
                Photo = TeamWorkloadImages.Avatar20,
                Projects = "Beacon",
                Remote = true,
                Location = "Porto",
                Allocated = 14,
                Capacity = 40,
                Tasks = 3,
                Performance = 3,
                WeeklyHours = new[] { 8, 20, 22, 22, 4, 16, 22, 4, 20, 18, 4, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 38,
                ParentID = 33,
                Name = "Events",
                Icon = "event",
                Projects = "Pulse",
                Remote = false,
                Location = "Lisbon",
                WeeklyHours = new[] { 18, 18, 30, 12, 30, 12, 36, 30, 72, 42, 42, 48 }
            });
            Add(new WorkloadItem()
            {
                ID = 39,
                ParentID = 38,
                Name = "Joana Ferreira",
                Role = "Events Manager",
                Photo = TeamWorkloadImages.Avatar05,
                Projects = "Pulse",
                Remote = false,
                Location = "Lisbon",
                Allocated = 24,
                Capacity = 40,
                Tasks = 5,
                Performance = 4,
                WeeklyHours = new[] { 8, 10, 14, 6, 12, 6, 16, 14, 30, 18, 20, 24 }
            });
            Add(new WorkloadItem()
            {
                ID = 40,
                ParentID = 38,
                Name = "Lucas Duarte",
                Role = "Event Coordinator",
                Photo = TeamWorkloadImages.Avatar08,
                Projects = "Pulse",
                Remote = false,
                Location = "Lisbon",
                Allocated = 15,
                Capacity = 40,
                Tasks = 4,
                Performance = 3.5,
                WeeklyHours = new[] { 6, 4, 8, 4, 10, 2, 12, 10, 24, 14, 12, 16 }
            });
            Add(new WorkloadItem()
            {
                ID = 41,
                ParentID = 38,
                Name = "Nadia Benali",
                Role = "Community Manager",
                Photo = TeamWorkloadImages.Avatar09,
                Projects = "Pulse",
                Remote = true,
                Location = "Porto",
                Allocated = 8,
                Capacity = 40,
                Tasks = 2,
                Performance = 3,
                WeeklyHours = new[] { 4, 4, 8, 2, 8, 4, 8, 6, 18, 10, 10, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 42,
                ParentID = -1,
                Name = "Sales",
                Icon = "sell",
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 288, 272, 96, 96, 272, 224, 288, 48, 256, 144, 240, 144 }
            });
            Add(new WorkloadItem()
            {
                ID = 43,
                ParentID = 42,
                Name = "Enterprise",
                Icon = "domain",
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 132, 66, 108, 48, 66, 78, 132, 66, 114, 30, 126, 72 }
            });
            Add(new WorkloadItem()
            {
                ID = 44,
                ParentID = 43,
                Name = "Sean Gallagher",
                Role = "Key Account Manager",
                Photo = TeamWorkloadImages.Avatar21,
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                Allocated = 36,
                Capacity = 40,
                Tasks = 7,
                Performance = 5,
                WeeklyHours = new[] { 44, 48, 18, 36, 38, 10, 30, 42, 48, 50, 22, 36 }
            });
            Add(new WorkloadItem()
            {
                ID = 45,
                ParentID = 43,
                Name = "Amelia Hughes",
                Role = "Account Executive",
                Photo = TeamWorkloadImages.Avatar22,
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                Allocated = 22,
                Capacity = 40,
                Tasks = 5,
                Performance = 4.5,
                WeeklyHours = new[] { 26, 10, 32, 38, 36, 24, 6, 38, 36, 26, 34, 22 }
            });
            Add(new WorkloadItem()
            {
                ID = 46,
                ParentID = 43,
                Name = "Kofi Mensah",
                Role = "Sales Engineer",
                Photo = TeamWorkloadImages.Avatar23,
                Projects = "Helix",
                Remote = true,
                Location = "Cork",
                Allocated = 14,
                Capacity = 40,
                Tasks = 3,
                Performance = 4,
                WeeklyHours = new[] { 12, 14, 8, 6, 28, 4, 18, 6, 24, 10, 8, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 47,
                ParentID = 42,
                Name = "Mid-Market",
                Icon = "storefront",
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 30, 78, 66, 42, 24, 48, 24, 36, 84, 12, 60, 48 }
            });
            Add(new WorkloadItem()
            {
                ID = 48,
                ParentID = 47,
                Name = "Patrick Doherty",
                Role = "Sales Manager",
                Photo = TeamWorkloadImages.Avatar10,
                Projects = "Helix",
                Remote = false,
                Location = "Dublin",
                Allocated = 22,
                Capacity = 40,
                Tasks = 5,
                Performance = 4,
                WeeklyHours = new[] { 12, 32, 24, 18, 10, 20, 10, 16, 34, 6, 24, 22 }
            });
            Add(new WorkloadItem()
            {
                ID = 49,
                ParentID = 47,
                Name = "Eva Lindqvist",
                Role = "Account Executive",
                Photo = TeamWorkloadImages.Avatar12,
                Projects = "Helix",
                Remote = true,
                Location = "Dublin",
                Allocated = 16,
                Capacity = 40,
                Tasks = 4,
                Performance = 4,
                WeeklyHours = new[] { 10, 28, 22, 14, 8, 16, 8, 12, 28, 4, 20, 16 }
            });
            Add(new WorkloadItem()
            {
                ID = 50,
                ParentID = 47,
                Name = "Omar Farouk",
                Role = "Sales Development Representative",
                Photo = TeamWorkloadImages.Avatar13,
                Projects = "Helix",
                Remote = false,
                Location = "Cork",
                Allocated = 10,
                Capacity = 40,
                Tasks = 3,
                Performance = 3.5,
                WeeklyHours = new[] { 8, 18, 20, 10, 6, 12, 6, 8, 22, 2, 16, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 51,
                ParentID = 42,
                Name = "Partnerships",
                Icon = "handshake",
                Projects = "Helix",
                Remote = true,
                Location = "Dublin",
                WeeklyHours = new[] { 8, 12, 12, 32, 20, 48, 36, 24, 44, 36, 8, 24 }
            });
            Add(new WorkloadItem()
            {
                ID = 52,
                ParentID = 51,
                Name = "Niall Brennan",
                Role = "Partnerships Manager",
                Photo = TeamWorkloadImages.Avatar16,
                Projects = "Helix",
                Remote = true,
                Location = "Dublin",
                Allocated = 16,
                Capacity = 40,
                Tasks = 4,
                Performance = 4,
                WeeklyHours = new[] { 6, 8, 8, 22, 14, 30, 24, 16, 28, 24, 6, 16 }
            });
            Add(new WorkloadItem()
            {
                ID = 53,
                ParentID = 51,
                Name = "Clara Jensen",
                Role = "Channel Account Manager",
                Photo = TeamWorkloadImages.Avatar14,
                Projects = "Helix",
                Remote = true,
                Location = "Cork",
                Allocated = 8,
                Capacity = 40,
                Tasks = 3,
                Performance = 3,
                WeeklyHours = new[] { 2, 4, 4, 10, 6, 18, 12, 8, 16, 12, 2, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 54,
                ParentID = -1,
                Name = "Product",
                Icon = "deployed_code",
                Projects = "Atlas, Orbit",
                Remote = false,
                Location = "Berlin",
                WeeklyHours = new[] { 104, 40, 96, 72, 24, 40, 72, 40, 112, 32, 40, 64 }
            });
            Add(new WorkloadItem()
            {
                ID = 55,
                ParentID = 54,
                Name = "Product Management",
                Icon = "view_kanban",
                Projects = "Atlas, Orbit",
                Remote = false,
                Location = "Berlin",
                WeeklyHours = new[] { 72, 44, 52, 72, 44, 40, 28, 60, 76, 36, 40, 40 }
            });
            Add(new WorkloadItem()
            {
                ID = 56,
                ParentID = 55,
                Name = "Felix Wagner",
                Role = "Senior Product Manager",
                Photo = TeamWorkloadImages.Avatar24,
                Projects = "Atlas, Orbit",
                Remote = false,
                Location = "Berlin",
                Allocated = 26,
                Capacity = 40,
                Tasks = 7,
                Performance = 5,
                WeeklyHours = new[] { 38, 46, 10, 12, 38, 50, 44, 48, 52, 12, 48, 26 }
            });
            Add(new WorkloadItem()
            {
                ID = 57,
                ParentID = 55,
                Name = "Mira Hoffmann",
                Role = "Product Manager",
                Photo = TeamWorkloadImages.Avatar25,
                Projects = "Orbit",
                Remote = true,
                Location = "Munich",
                Allocated = 14,
                Capacity = 40,
                Tasks = 5,
                Performance = 4,
                WeeklyHours = new[] { 16, 8, 18, 14, 26, 14, 12, 6, 4, 24, 12, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 58,
                ParentID = 54,
                Name = "Analytics",
                Icon = "query_stats",
                Projects = "Atlas",
                Remote = true,
                Location = "Berlin",
                WeeklyHours = new[] { 20, 28, 8, 36, 8, 44, 48, 20, 8, 28, 40, 24 }
            });
            Add(new WorkloadItem()
            {
                ID = 59,
                ParentID = 58,
                Name = "Jana Schulz",
                Role = "Product Analyst",
                Photo = TeamWorkloadImages.Avatar27,
                Projects = "Atlas",
                Remote = true,
                Location = "Berlin",
                Allocated = 14,
                Capacity = 40,
                Tasks = 4,
                Performance = 4.5,
                WeeklyHours = new[] { 12, 16, 6, 20, 6, 26, 28, 12, 6, 16, 22, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 60,
                ParentID = 58,
                Name = "Arjun Mehta",
                Role = "Data Analyst",
                Photo = TeamWorkloadImages.Avatar19,
                Projects = "Atlas",
                Remote = false,
                Location = "Munich",
                Allocated = 10,
                Capacity = 40,
                Tasks = 3,
                Performance = 4.5,
                WeeklyHours = new[] { 8, 12, 2, 16, 2, 18, 20, 8, 2, 12, 18, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 61,
                ParentID = -1,
                Name = "Finance",
                Icon = "account_balance",
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 72, 72, 32, 96, 40, 80, 24, 56, 104, 104, 80, 56 }
            });
            Add(new WorkloadItem()
            {
                ID = 62,
                ParentID = 61,
                Name = "Accounting",
                Icon = "calculate",
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 20, 68, 40, 72, 24, 36, 40, 44, 12, 28, 20, 36 }
            });
            Add(new WorkloadItem()
            {
                ID = 63,
                ParentID = 62,
                Name = "Declan Murphy",
                Role = "Senior Accountant",
                Photo = TeamWorkloadImages.Avatar26,
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 24,
                Capacity = 40,
                Tasks = 5,
                Performance = 3.5,
                WeeklyHours = new[] { 8, 16, 8, 14, 24, 46, 10, 38, 10, 8, 32, 24 }
            });
            Add(new WorkloadItem()
            {
                ID = 64,
                ParentID = 62,
                Name = "Zofia Nowak",
                Role = "Accountant",
                Photo = TeamWorkloadImages.Avatar27,
                Projects = "Beacon",
                Remote = false,
                Location = "Cork",
                Allocated = 12,
                Capacity = 40,
                Tasks = 4,
                Performance = 3.5,
                WeeklyHours = new[] { 20, 16, 14, 12, 16, 12, 16, 4, 6, 18, 4, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 65,
                ParentID = 61,
                Name = "Payroll",
                Icon = "payments",
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 28, 40, 8, 32, 32, 36, 12, 12, 8, 20, 24, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 66,
                ParentID = 65,
                Name = "Siobhan Quinn",
                Role = "Payroll Specialist",
                Photo = TeamWorkloadImages.Avatar25,
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 12,
                Capacity = 40,
                Tasks = 4,
                Performance = 3,
                WeeklyHours = new[] { 16, 24, 6, 20, 18, 22, 8, 8, 6, 12, 14, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 67,
                ParentID = 65,
                Name = "Stefan Horvat",
                Role = "Payroll Administrator",
                Photo = TeamWorkloadImages.Avatar31,
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 8,
                Capacity = 40,
                Tasks = 2,
                Performance = 2,
                WeeklyHours = new[] { 12, 16, 2, 12, 14, 14, 4, 4, 2, 8, 10, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 68,
                ParentID = -1,
                Name = "Operations",
                Icon = "manufacturing",
                Projects = "Helix, Nova",
                Remote = false,
                Location = "Sofia",
                WeeklyHours = new[] { 70, 130, 90, 30, 70, 40, 90, 100, 130, 80, 30, 70 }
            });
            Add(new WorkloadItem()
            {
                ID = 69,
                ParentID = 68,
                Name = "Logistics",
                Icon = "local_shipping",
                Projects = "Helix, Nova",
                Remote = false,
                Location = "Sofia",
                WeeklyHours = new[] { 60, 42, 54, 18, 12, 48, 84, 48, 30, 30, 108, 54 }
            });
            Add(new WorkloadItem()
            {
                ID = 70,
                ParentID = 69,
                Name = "Georgi Dimitrov",
                Role = "Logistics Manager",
                Photo = TeamWorkloadImages.Avatar28,
                Projects = "Helix, Nova",
                Remote = false,
                Location = "Sofia",
                Allocated = 24,
                Capacity = 40,
                Tasks = 6,
                Performance = 3,
                WeeklyHours = new[] { 20, 32, 48, 16, 12, 44, 20, 32, 14, 46, 22, 24 }
            });
            Add(new WorkloadItem()
            {
                ID = 71,
                ParentID = 69,
                Name = "Petar Iliev",
                Role = "Logistics Coordinator",
                Photo = TeamWorkloadImages.Avatar29,
                Projects = "Helix",
                Remote = false,
                Location = "Plovdiv",
                Allocated = 18,
                Capacity = 40,
                Tasks = 5,
                Performance = 2.5,
                WeeklyHours = new[] { 10, 4, 18, 22, 14, 16, 34, 30, 12, 24, 30, 18 }
            });
            Add(new WorkloadItem()
            {
                ID = 72,
                ParentID = 69,
                Name = "Yana Koleva",
                Role = "Supply Planner",
                Photo = TeamWorkloadImages.Avatar30,
                Projects = "Nova",
                Remote = true,
                Location = "Varna",
                Allocated = 12,
                Capacity = 40,
                Tasks = 4,
                Performance = 2,
                WeeklyHours = new[] { 4, 10, 22, 20, 14, 22, 12, 4, 8, 10, 8, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 73,
                ParentID = 68,
                Name = "Facilities",
                Icon = "apartment",
                Projects = "Nova",
                Remote = false,
                Location = "Sofia",
                WeeklyHours = new[] { 20, 16, 12, 8, 16, 8, 8, 8, 8, 8, 16, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 74,
                ParentID = 73,
                Name = "Ivan Georgiev",
                Role = "Facilities Manager",
                Photo = TeamWorkloadImages.Avatar38,
                Projects = "Nova",
                Remote = false,
                Location = "Sofia",
                Allocated = 8,
                Capacity = 40,
                Tasks = 4,
                Performance = 3,
                WeeklyHours = new[] { 12, 10, 8, 6, 10, 6, 6, 6, 6, 6, 10, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 75,
                ParentID = 73,
                Name = "Mila Hristova",
                Role = "Office Coordinator",
                Photo = TeamWorkloadImages.Avatar32,
                Projects = "Nova",
                Remote = false,
                Location = "Plovdiv",
                Allocated = 4,
                Capacity = 40,
                Tasks = 3,
                Performance = 2,
                WeeklyHours = new[] { 8, 6, 4, 2, 6, 2, 2, 2, 2, 2, 6, 4 }
            });
            Add(new WorkloadItem()
            {
                ID = 76,
                ParentID = -1,
                Name = "People & Culture",
                Icon = "groups",
                Projects = "Pulse",
                Remote = true,
                Location = "Berlin",
                WeeklyHours = new[] { 24, 24, 18, 30, 48, 54, 24, 66, 72, 30, 42, 36 }
            });
            Add(new WorkloadItem()
            {
                ID = 77,
                ParentID = 76,
                Name = "Talent",
                Icon = "person_search",
                Projects = "Pulse",
                Remote = true,
                Location = "Berlin",
                WeeklyHours = new[] { 48, 12, 66, 30, 66, 66, 48, 36, 30, 60, 18, 36 }
            });
            Add(new WorkloadItem()
            {
                ID = 78,
                ParentID = 77,
                Name = "Matthias Krause",
                Role = "Talent Partner",
                Photo = TeamWorkloadImages.Avatar31,
                Projects = "Pulse",
                Remote = true,
                Location = "Berlin",
                Allocated = 18,
                Capacity = 40,
                Tasks = 5,
                Performance = 4.5,
                WeeklyHours = new[] { 20, 16, 16, 24, 8, 14, 8, 26, 16, 20, 22, 18 }
            });
            Add(new WorkloadItem()
            {
                ID = 79,
                ParentID = 77,
                Name = "Leila Haddad",
                Role = "Recruiter",
                Photo = TeamWorkloadImages.Avatar32,
                Projects = "Pulse",
                Remote = true,
                Location = "Berlin",
                Allocated = 12,
                Capacity = 40,
                Tasks = 4,
                Performance = 4,
                WeeklyHours = new[] { 10, 18, 20, 22, 8, 20, 18, 22, 10, 8, 4, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 80,
                ParentID = 77,
                Name = "Tobias Lang",
                Role = "People Operations",
                Photo = TeamWorkloadImages.Avatar33,
                Projects = "Pulse",
                Remote = false,
                Location = "Hamburg",
                Allocated = 6,
                Capacity = 40,
                Tasks = 2,
                Performance = 3.5,
                WeeklyHours = new[] { 4, 4, 4, 4, 6, 4, 4, 4, 6, 12, 6, 6 }
            });
            Add(new WorkloadItem()
            {
                ID = 81,
                ParentID = -1,
                Name = "Legal",
                Icon = "balance",
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 16, 56, 56, 56, 72, 24, 72, 16, 16, 16, 16, 40 }
            });
            Add(new WorkloadItem()
            {
                ID = 82,
                ParentID = 81,
                Name = "Compliance",
                Icon = "gavel",
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                WeeklyHours = new[] { 16, 40, 72, 40, 56, 72, 72, 32, 40, 64, 80, 40 }
            });
            Add(new WorkloadItem()
            {
                ID = 83,
                ParentID = 82,
                Name = "Aoife Kelly",
                Role = "Senior Counsel",
                Photo = TeamWorkloadImages.Avatar34,
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 15,
                Capacity = 40,
                Tasks = 3,
                Performance = 4,
                WeeklyHours = new[] { 26, 24, 12, 22, 26, 12, 14, 18, 16, 14, 12, 16 }
            });
            Add(new WorkloadItem()
            {
                ID = 84,
                ParentID = 82,
                Name = "Rory Walsh",
                Role = "Compliance Officer",
                Photo = TeamWorkloadImages.Avatar35,
                Projects = "Beacon",
                Remote = false,
                Location = "Dublin",
                Allocated = 12,
                Capacity = 40,
                Tasks = 3,
                Performance = 3.5,
                WeeklyHours = new[] { 16, 6, 20, 24, 4, 20, 4, 18, 14, 6, 18, 12 }
            });
            Add(new WorkloadItem()
            {
                ID = 85,
                ParentID = 82,
                Name = "Hugo Marchand",
                Role = "Contracts Manager",
                Photo = TeamWorkloadImages.Avatar36,
                Projects = "Beacon",
                Remote = true,
                Location = "Dublin",
                Allocated = 10,
                Capacity = 40,
                Tasks = 2,
                Performance = 3.5,
                WeeklyHours = new[] { 10, 10, 6, 6, 6, 8, 12, 20, 12, 18, 6, 10 }
            });
            Add(new WorkloadItem()
            {
                ID = 86,
                ParentID = 82,
                Name = "Sinéad Doyle",
                Role = "Paralegal",
                Photo = TeamWorkloadImages.Avatar37,
                Projects = "Beacon",
                Remote = false,
                Location = "Cork",
                Allocated = 6,
                Capacity = 40,
                Tasks = 1,
                Performance = 3,
                WeeklyHours = new[] { 4, 10, 10, 6, 6, 10, 4, 4, 8, 8, 8, 6 }
            });
            Add(new WorkloadItem()
            {
                ID = 87,
                ParentID = -1,
                Name = "IT & Security",
                Icon = "shield_lock",
                Projects = "Atlas, Helix",
                Remote = true,
                Location = "Sofia",
                WeeklyHours = new[] { 100, 20, 20, 90, 20, 70, 40, 40, 20, 80, 50, 50 }
            });
            Add(new WorkloadItem()
            {
                ID = 88,
                ParentID = 87,
                Name = "IT Support",
                Icon = "devices",
                Projects = "Atlas, Helix",
                Remote = true,
                Location = "Sofia",
                WeeklyHours = new[] { 18, 24, 24, 66, 48, 30, 60, 36, 54, 30, 12, 42 }
            });
            Add(new WorkloadItem()
            {
                ID = 89,
                ParentID = 88,
                Name = "Nikolay Stoyanov",
                Role = "IT Support Lead",
                Photo = TeamWorkloadImages.Avatar38,
                Projects = "Atlas, Helix",
                Remote = false,
                Location = "Sofia",
                Allocated = 20,
                Capacity = 40,
                Tasks = 5,
                Performance = 2.5,
                WeeklyHours = new[] { 4, 24, 30, 6, 30, 32, 12, 24, 26, 6, 20, 20 }
            });
            Add(new WorkloadItem()
            {
                ID = 90,
                ParentID = 88,
                Name = "Viktor Angelov",
                Role = "Systems Administrator",
                Photo = TeamWorkloadImages.Avatar39,
                Projects = "Atlas",
                Remote = true,
                Location = "Sofia",
                Allocated = 14,
                Capacity = 40,
                Tasks = 4,
                Performance = 2,
                WeeklyHours = new[] { 24, 26, 8, 10, 26, 10, 24, 24, 20, 22, 26, 14 }
            });
            Add(new WorkloadItem()
            {
                ID = 91,
                ParentID = 88,
                Name = "Radoslav Todorov",
                Role = "IT Technician",
                Photo = TeamWorkloadImages.Avatar40,
                Projects = "Helix",
                Remote = true,
                Location = "Plovdiv",
                Allocated = 8,
                Capacity = 40,
                Tasks = 3,
                Performance = 1.5,
                WeeklyHours = new[] { 10, 4, 12, 10, 4, 12, 6, 4, 12, 8, 6, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 92,
                ParentID = 87,
                Name = "Security",
                Icon = "lock",
                Projects = "Helix",
                Remote = false,
                Location = "Sofia",
                WeeklyHours = new[] { 8, 8, 8, 12, 8, 8, 16, 8, 12, 8, 12, 8 }
            });
            Add(new WorkloadItem()
            {
                ID = 93,
                ParentID = 92,
                Name = "Dimitar Vasilev",
                Role = "Security Engineer",
                Photo = TeamWorkloadImages.Avatar28,
                Projects = "Helix",
                Remote = false,
                Location = "Sofia",
                Allocated = 6,
                Capacity = 40,
                Tasks = 3,
                Performance = 2.5,
                WeeklyHours = new[] { 6, 6, 6, 8, 6, 6, 10, 6, 8, 6, 8, 6 }
            });
            Add(new WorkloadItem()
            {
                ID = 94,
                ParentID = 92,
                Name = "Elif Yilmaz",
                Role = "Security Analyst",
                Photo = TeamWorkloadImages.Avatar17,
                Projects = "Helix",
                Remote = true,
                Location = "Varna",
                Allocated = 2,
                Capacity = 40,
                Tasks = 2,
                Performance = 1.5,
                WeeklyHours = new[] { 2, 2, 2, 4, 2, 2, 6, 2, 4, 2, 4, 2 }
            });
        }
    }
}

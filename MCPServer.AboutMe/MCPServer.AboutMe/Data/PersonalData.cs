namespace MCPServer.AboutMe.Data
{
    public static class PersonalDataStore
    {
        public static PersonalData GetPersonalData() => new PersonalData
        {
            AboutMe = new AboutMe
            {
                Name = "John Doe",
                Age = 30,
                Profession = "Software Developer",
                Location = "New York, USA",
                Interests = new[] { "Coding", "Hiking", "Photography" }
            },
            FuturePlans = new FuturePlans
            {
                Career = "Become a Senior Developer",
                Education = "Pursue a Master's Degree in Computer Science",
                Personal = "Travel to 10 new countries",
                Timeline = "Next 5 years"
            },
            TripPlans = new[]
            {
                new TripPlan
                {
                    Destination = "Japan",
                    Dates = "April 2024",
                    Purpose = "Explore culture and technology"
                },
                new TripPlan
                {
                    Destination = "Italy",
                    Dates = "September 2024",
                    Purpose = "Experience art and cuisine"
                }
            },
            FinancialPlans = new FinancialPlans
            {
                SavingsGoal = "$50,000 for emergency fund",
                Investments = "Invest in index funds and real estate",
                MajorPurchases = "Buy a house within 3 years",
                RetirementPlan = "Retire by age 60 with sufficient savings"
            }
        };
    }
    public record PersonalData
    {
        public required AboutMe AboutMe { get; init; }
        public required FuturePlans FuturePlans { get; init; }
        public required TripPlan[] TripPlans { get; init; }
        public required FinancialPlans FinancialPlans { get; init; }
    }


    public record AboutMe
    {
        public required string Name { get; init; }
        public required int Age { get; init; }
        public required string Profession { get; init; }
        public required string Location { get; init; }
        public required string[] Interests { get; init; }
    }

    public record FuturePlans
    {
        public required string Career { get; init; }
        public required string Education { get; init; }
        public required string Personal { get; init; }
        public required string Timeline { get; init; }
    }

    public record TripPlan
    {
        public required string Destination { get; init; }
        public required string Dates { get; init; }
        public required string Purpose { get; init; }
    }

    public record FinancialPlans
    {
        public required string SavingsGoal { get; init; }
        public required string Investments { get; init; }
        public required string MajorPurchases { get; init; }
        public required string RetirementPlan { get; init; }
    }
}

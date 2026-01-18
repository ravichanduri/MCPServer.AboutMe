using MCPServer.AboutMe.Data;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace MCPServer.AboutMe.MCPTools
{
    [McpServerToolType]
    public class PersonalInfoTools
    {
        private static readonly PersonalData Data = PersonalDataStore.GetPersonalData();
        [McpServerTool]
        [Description("Get personal information about the user including name, age, profession, location, and interests")]
        public static string GetAboutMe()
        {
            return JsonSerializer.Serialize(Data.AboutMe, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Get user's future plans including career, education, and personal goals with timeline")]
        public static string GetFuturePlans()
        {
            return JsonSerializer.Serialize(Data.FuturePlans, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Get user's upcoming trip plans including destinations, dates, and purposes")]
        public static string GetTripPlans()
        {
            return JsonSerializer.Serialize(Data.TripPlans, new JsonSerializerOptions { WriteIndented = true });
        }

        [McpServerTool]
        [Description("Get user's financial plans including savings goals, investments, and major purchases")]
        public static string GetFinancialPlans()
        {
            return JsonSerializer.Serialize(Data.FinancialPlans, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}

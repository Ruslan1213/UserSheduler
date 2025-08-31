namespace UserSheduler.Application.Configurations;

public class ShedulerConfiguration
{
    public static string SectionName => "ShedulerConfiguration";

    public int CheckIntervalInMinutes { get; set; }

    public int MaxWorksForUser { get; set; }

    public int PreviosIterationsCount { get; set; }
}

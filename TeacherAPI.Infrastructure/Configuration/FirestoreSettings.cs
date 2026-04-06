namespace TeacherAPI.Infrastructure.Configuration;

public sealed class FirestoreSettings
{
    public const string SectionName = "Firestore";

    public string ProjectId { get; init; } = string.Empty;
    public string ServiceAccountPath { get; init; } = string.Empty;
}
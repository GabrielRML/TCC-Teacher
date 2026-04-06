using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TeacherAPI.Domain.Repositories;
using TeacherAPI.Infrastructure.Configuration;
using TeacherAPI.Infrastructure.Repositories;

namespace TeacherAPI.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(FirestoreSettings.SectionName).Get<FirestoreSettings>() ?? new FirestoreSettings();

        if (string.IsNullOrWhiteSpace(settings.ProjectId))
        {
            throw new InvalidOperationException("Firestore:ProjectId configuration is required.");
        }

        if (string.IsNullOrWhiteSpace(settings.ServiceAccountPath))
        {
            throw new InvalidOperationException("Firestore:ServiceAccountPath configuration is required.");
        }

        if (!File.Exists(settings.ServiceAccountPath))
        {
            throw new FileNotFoundException("Firestore service account file was not found.", settings.ServiceAccountPath);
        }

        var credential = GoogleCredential.FromFile(settings.ServiceAccountPath);
        var firestoreDb = new FirestoreDbBuilder
        {
            ProjectId = settings.ProjectId,
            Credential = credential
        }.Build();

        services.AddSingleton(settings);
        services.AddSingleton(firestoreDb);
        services.AddScoped<IProfessorRepository, ProfessorRepository>();

        return services;
    }
}
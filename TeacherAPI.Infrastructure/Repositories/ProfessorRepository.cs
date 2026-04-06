using Google.Cloud.Firestore;
using TeacherAPI.Domain.Aggregates.ProfessorAggregate;
using TeacherAPI.Domain.Repositories;

namespace TeacherAPI.Infrastructure.Repositories;

public sealed class ProfessorRepository(FirestoreDb firestoreDb) : IProfessorRepository
{
    private const string Collection = "teachers";
    private CollectionReference CollectionRef => firestoreDb.Collection(Collection);

    public async Task<Professor> AddAsync(Professor professor)
    {
        var docRef = CollectionRef.Document();
        professor.SetId(docRef.Id);

        var data = new Dictionary<string, object?>
        {
            ["id"] = professor.Id,
            ["name"] = professor.Name,
            ["subject"] = professor.Subject.Value,
            ["email"] = professor.Email.Value,
            ["isActive"] = professor.IsActive,
            ["createdAt"] = FieldValue.ServerTimestamp
        };

        await docRef.SetAsync(data);
        var createdDoc = await docRef.GetSnapshotAsync();
        return Map(createdDoc);
    }

    public async Task<Professor?> GetByIdAsync(string id)
    {
        var snapshot = await CollectionRef.Document(id).GetSnapshotAsync();
        return snapshot.Exists ? Map(snapshot) : null;
    }

    public async Task<IReadOnlyList<Professor>> GetAllAsync(int pageNumber, int pageSize)
    {
        var offset = (pageNumber - 1) * pageSize;
        var query = CollectionRef.OrderBy("name").Offset(offset).Limit(pageSize);
        var snapshot = await query.GetSnapshotAsync();
        return snapshot.Documents.Select(Map).ToList();
    }

    public async Task<Professor> UpdateAsync(Professor professor)
    {
        var docRef = CollectionRef.Document(professor.Id);
        var updateData = new Dictionary<string, object?>
        {
            ["id"] = professor.Id,
            ["name"] = professor.Name,
            ["subject"] = professor.Subject.Value,
            ["email"] = professor.Email.Value,
            ["isActive"] = professor.IsActive,
            ["createdAt"] = professor.CreatedAt is null
                ? FieldValue.ServerTimestamp
                : Timestamp.FromDateTime(DateTime.SpecifyKind(professor.CreatedAt.Value, DateTimeKind.Utc))
        };

        await docRef.SetAsync(updateData);
        var updated = await docRef.GetSnapshotAsync();
        return Map(updated);
    }

    public Task DeleteAsync(string id) =>
        CollectionRef.Document(id).DeleteAsync();

    public async Task<IReadOnlyList<Professor>> SearchAsync(ProfessorSearchCriteria criteria)
    {
        Query query = CollectionRef;

        if (!string.IsNullOrWhiteSpace(criteria.Subject))
        {
            query = query.WhereEqualTo("subject", criteria.Subject.Trim());
        }

        if (criteria.IsActive.HasValue)
        {
            query = query.WhereEqualTo("isActive", criteria.IsActive.Value);
        }

        if (string.Equals(criteria.OrderBy, "name", StringComparison.OrdinalIgnoreCase))
        {
            query = query.OrderBy("name");
        }

        if (criteria.Limit.HasValue)
        {
            query = query.Limit(criteria.Limit.Value);
        }

        var snapshot = await query.GetSnapshotAsync();
        return snapshot.Documents.Select(Map).ToList();
    }

    private static Professor Map(DocumentSnapshot document)
    {
        var name = document.TryGetValue("name", out string? nameValue) ? nameValue ?? string.Empty : string.Empty;
        var subject = document.TryGetValue("subject", out string? subjectValue) ? subjectValue ?? string.Empty : string.Empty;
        var email = document.TryGetValue("email", out string? emailValue) ? emailValue ?? string.Empty : string.Empty;
        var isActive = document.TryGetValue("isActive", out bool activeValue) && activeValue;
        DateTime? createdAt = null;

        if (document.TryGetValue<Timestamp>("createdAt", out var createdAtValue))
        {
            createdAt = createdAtValue.ToDateTime();
        }

        return Professor.Rehydrate(document.Id, name, subject, email, isActive, createdAt);
    }
}
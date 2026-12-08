using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Contracts;
using TheSingularityWorkshop.SingularityLaboratories.Persistence;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class FileSystemLaboratoryStaffAssignmentStoreTests
{
    private static readonly DateTimeOffset AssignedAt =
        new(2026, 12, 7, 20, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task SaveAndGetAsync_RoundTripsResponsibilityAndOpaquePrincipalReferences()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentStore(directory);
            var expected = CreateAssignment("assignment-1", "materials-lab", "host-principal-42");

            await store.SaveAsync(expected);
            var actual = await store.GetAsync(expected.AssignmentId);

            Assert.That(actual, Is.EqualTo(expected));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task SaveAsync_DoesNotReplaceAnExistingAssignmentIdentity()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentStore(directory);
            var original = CreateAssignment("assignment-1", "materials-lab", "host-principal-42");
            var replacement = CreateAssignment("assignment-1", "materials-lab", "different-principal");

            await store.SaveAsync(original);

            Assert.ThrowsAsync<IOException>(async () => await store.SaveAsync(replacement));
            Assert.That(await store.GetAsync(original.AssignmentId), Is.EqualTo(original));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task ListAsync_ReturnsOnlyTheRequestedLaboratoryInStableIdentityOrder()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentStore(directory);
            var second = CreateAssignment("assignment-b", "materials-lab", "principal-b");
            var first = CreateAssignment("assignment-a", "materials-lab", "principal-a");
            var other = CreateAssignment("assignment-c", "physics-lab", "principal-c");

            await store.SaveAsync(second);
            await store.SaveAsync(other);
            await store.SaveAsync(first);

            var actual = await store.ListAsync("materials-lab");

            Assert.That(actual.Select(item => item.AssignmentId),
                Is.EqualTo(new[] { "assignment-a", "assignment-b" }));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task GetAsync_ReturnsNullForAnUnknownAssignment()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentStore(directory);

            Assert.That(await store.GetAsync("not-present"), Is.Null);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    public async Task SaveAndGetAsync_TreatsAssignmentIdentityAsDataRatherThanAPath()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new FileSystemLaboratoryStaffAssignmentStore(directory);
            var expected = CreateAssignment("../outside/assignment", "materials-lab", "principal-1");

            await store.SaveAsync(expected);

            Assert.That(await store.GetAsync(expected.AssignmentId), Is.EqualTo(expected));
            Assert.That(Directory.GetFiles(directory, "*.json"), Has.Length.EqualTo(1));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static LaboratoryStaffAssignment CreateAssignment(
        string assignmentId,
        string laboratoryId,
        string principalId) =>
        new(
            assignmentId,
            laboratoryId,
            principalId,
            LaboratoryStaffRole.Researcher,
            AssignedAt,
            "host-assigning-principal",
            AssignedAt.AddDays(30));

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            "singularity-laboratory-staff-store-tests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}

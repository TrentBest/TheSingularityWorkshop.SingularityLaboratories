using System.Security.Cryptography;
using System.Text.Json;
using NUnit.Framework;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class StoryBuilderAuthoredSceneBeatConsumerTests
{
    private const string ExpectedManifestSha256 =
        "6838c7b9d2cde8232d468be94aca5e50dff50b4a609ccac97d1db96026478285";

    private static readonly string[] ExpectedBeatIds =
    [
        "20000000-0000-4000-8000-000000000001",
        "20000000-0000-4000-8000-000000000002",
        "20000000-0000-4000-8000-000000000003",
        "20000000-0000-4000-8000-000000000004",
        "20000000-0000-4000-8000-000000000005",
        "20000000-0000-4000-8000-000000000006",
        "20000000-0000-4000-8000-000000000007"
    ];

    [Test]
    public async Task StoryBuilderManifest_IsPinnedAndPreservesCanonicalAuthoredContent()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "storybuilder-authored-scene-beat.v1.json");
        var bytes = await File.ReadAllBytesAsync(path);
        var digest = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

        Assert.That(digest, Is.EqualTo(ExpectedManifestSha256),
            "The exact upstream manifest bytes changed. Review a new StoryBuilder revision before updating this pin.");

        using var document = JsonDocument.Parse(bytes);
        var root = document.RootElement;
        Assert.Multiple(() =>
        {
            Assert.That(root.GetProperty("schema").GetString(), Is.EqualTo("storybuilder.authored-scene-beat.v1"));
            Assert.That(root.GetProperty("workspaceId").GetString(), Is.EqualTo("10000000-0000-4000-8000-000000000001"));
            Assert.That(root.GetProperty("sceneId").GetString(), Is.EqualTo("10000000-0000-4000-8000-000000000002"));
            Assert.That(root.GetProperty("sceneRevisionId").GetString(), Is.EqualTo("10000000-0000-4000-8000-000000000003"));
            Assert.That(root.GetProperty("sceneRevisionNumber").GetInt32(), Is.EqualTo(1));
            Assert.That(root.GetProperty("supersedesRevisionId").ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(root.GetProperty("title").GetString(), Is.EqualTo("From the Unknown to Evidence"));
            Assert.That(root.GetProperty("status").GetString(), Is.EqualTo("readyForReview"));
            Assert.That(root.GetProperty("captureMode").GetString(), Is.EqualTo("beatByBeat"));
        });

        var beats = root.GetProperty("beats").EnumerateArray().ToArray();
        Assert.That(beats, Has.Length.EqualTo(7));
        Assert.That(beats.Sum(x => x.GetProperty("intendedDurationMilliseconds").GetInt32()), Is.EqualTo(65_000));

        for (var index = 0; index < beats.Length; index++)
        {
            var beat = beats[index];
            Assert.Multiple(() =>
            {
                Assert.That(beat.GetProperty("id").GetString(), Is.EqualTo(ExpectedBeatIds[index]));
                Assert.That(beat.GetProperty("sequence").GetInt32(), Is.EqualTo(index + 1));
                Assert.That(beat.GetProperty("status").GetString(), Is.EqualTo("proposed"));
                Assert.That(beat.GetProperty("intent").GetString(), Is.Not.Empty);
                Assert.That(beat.GetProperty("eventIds").GetArrayLength(), Is.Zero,
                    "Editorial beats must not be promoted into canonical world events.");
                Assert.That(beat.GetProperty("mediaReferences").GetArrayLength(), Is.Zero,
                    "No media asset or playback rights are implied by this proposal.");
            });

            var alternatives = beat.GetProperty("textAlternatives").EnumerateArray().ToArray();
            Assert.That(alternatives.Any(x => x.GetProperty("kind").GetString() == "caption"), Is.True);
            Assert.That(alternatives.Any(x => x.GetProperty("kind").GetString() == "accessibilityDescription"), Is.True);
            Assert.That(alternatives.All(x => !string.IsNullOrWhiteSpace(x.GetProperty("text").GetString())), Is.True);
        }

        var roundTripBytes = JsonSerializer.SerializeToUtf8Bytes(root);
        using var roundTrip = JsonDocument.Parse(roundTripBytes);
        var roundTripBeats = roundTrip.RootElement.GetProperty("beats").EnumerateArray().ToArray();
        Assert.That(roundTripBeats.Select(x => x.GetProperty("id").GetString()), Is.EqualTo(ExpectedBeatIds));
        Assert.That(roundTrip.RootElement.GetProperty("sceneRevisionId").GetString(),
            Is.EqualTo(root.GetProperty("sceneRevisionId").GetString()));
        Assert.That(roundTripBeats.Select(x => x.GetProperty("intent").GetString()),
            Is.EqualTo(beats.Select(x => x.GetProperty("intent").GetString())));
    }

    [Test]
    public async Task ConsumerMap_CoversEachCanonicalBeatOnceAndMarksUnbuiltPortrayalsHonestly()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "laboratories-opening-consumer-map.v1.json");
        using var document = JsonDocument.Parse(await File.ReadAllBytesAsync(path));
        var root = document.RootElement;
        var source = root.GetProperty("source");

        Assert.Multiple(() =>
        {
            Assert.That(root.GetProperty("schemaVersion").GetInt32(), Is.EqualTo(1));
            Assert.That(source.GetProperty("schema").GetString(), Is.EqualTo("storybuilder.authored-scene-beat.v1"));
            Assert.That(source.GetProperty("sceneId").GetString(), Is.EqualTo("10000000-0000-4000-8000-000000000002"));
            Assert.That(source.GetProperty("sceneRevisionId").GetString(), Is.EqualTo("10000000-0000-4000-8000-000000000003"));
            Assert.That(source.GetProperty("manifestSha256").GetString(), Is.EqualTo(ExpectedManifestSha256));
        });

        var mappings = root.GetProperty("mappings").EnumerateArray().ToArray();
        Assert.That(mappings, Has.Length.EqualTo(ExpectedBeatIds.Length));
        Assert.That(mappings.Select(x => x.GetProperty("beatId").GetString()), Is.EqualTo(ExpectedBeatIds));
        Assert.That(mappings.Select(x => x.GetProperty("targetId").GetString()).Distinct(StringComparer.Ordinal).Count(),
            Is.EqualTo(mappings.Length));

        Assert.Multiple(() =>
        {
            Assert.That(mappings[0].GetProperty("status").GetString(), Is.EqualTo("planned"));
            Assert.That(mappings[1].GetProperty("status").GetString(), Is.EqualTo("planned"));
            Assert.That(mappings[2].GetProperty("targetId").GetString(), Is.EqualTo("orientation.design"));
            Assert.That(mappings[2].GetProperty("status").GetString(), Is.EqualTo("implemented"));
            Assert.That(mappings[3].GetProperty("targetId").GetString(), Is.EqualTo("orientation.measure"));
            Assert.That(mappings[3].GetProperty("status").GetString(), Is.EqualTo("implemented"));
            Assert.That(mappings[4].GetProperty("targetId").GetString(), Is.EqualTo("orientation.evidence"));
            Assert.That(mappings[4].GetProperty("status").GetString(), Is.EqualTo("implemented"));
            Assert.That(mappings[5].GetProperty("status").GetString(), Is.EqualTo("planned"));
            Assert.That(mappings[6].GetProperty("targetId").GetString(), Is.EqualTo("orientation.entry"));
            Assert.That(mappings[6].GetProperty("status").GetString(), Is.EqualTo("implemented"));
        });
    }
    [Test]
    public async Task FirstPersonExperience_DeclaresThePinnedRevisionAndImplementedStationBindings()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "first-person.html");
        var html = await File.ReadAllTextAsync(path);

        Assert.Multiple(() =>
        {
            Assert.That(html, Does.Contain("name=\"storybuilder-scene-revision\" content=\"10000000-0000-4000-8000-000000000003\""));
            Assert.That(html, Does.Contain($"name=\"storybuilder-manifest-sha256\" content=\"{ExpectedManifestSha256}\""));
            Assert.That(html, Does.Contain("data-story-beat-id=\"20000000-0000-4000-8000-000000000007\""));
            Assert.That(html, Does.Contain("storyBeatId:\"20000000-0000-4000-8000-000000000003\""));
            Assert.That(html, Does.Contain("storyBeatId:\"20000000-0000-4000-8000-000000000004\""));
            Assert.That(html, Does.Contain("storyBeatId:\"20000000-0000-4000-8000-000000000005\""));
            Assert.That(html, Does.Contain("station.storyBeatId"));
            Assert.That(html, Does.Contain("SCENE REVISION: 10000000-0000-4000-8000-000000000003 (PROPOSED)"));
        });
    }

}

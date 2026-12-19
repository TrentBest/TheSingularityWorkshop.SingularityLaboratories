using TheSingularityWorkshop.SingularityLaboratories.Contracts;

namespace TheSingularityWorkshop.SingularityLaboratories.Experiments;

/// <summary>
/// Reproducible categorical model for the fictional shrink-ray teaching specimen.
/// This model describes a designed game scenario, not a physical or biological process.
/// </summary>
public static class ShrinkRayExperiment
{
    public const string ExperimentId = "fictional.shrink-ray-incident";
    public const string ExperimentVersion = "1.0.0";
    public const uint MaximumSeed = uint.MaxValue;

    /// <summary>Every outcome has this exact rational theoretical probability.</summary>
    public const int TheoreticalProbabilityNumerator = 1;
    public const int TheoreticalProbabilityDenominator = 3;

    /// <summary>Creates the canonical versioned Laboratories experiment declaration.</summary>
    public static ExperimentDefinition CreateDefinition() =>
        new(
            ExperimentId,
            ExperimentVersion,
            "Shrink-Ray Incident — fictional categorical teaching experiment",
            "fictional.shrink-ray-categorical",
            "1.0.0",
            ScientificValidationLevel.ConceptDemonstration,
            [
                "The outcome space contains exactly three mutually exclusive and exhaustive categories.",
                "Each category has the same designed theoretical probability: one third.",
                "The animal identity supplied at activation is fixed before outcome selection and is not rerolled for the fusion outcome."
            ],
            [
                "The shrink ray, scale changes, and player/animal fusion are fictional.",
                "The categorical probabilities describe this designed scenario, not physical or biological likelihood.",
                "Seeded sample frequencies are computational observations, not empirical scientific evidence.",
                "The Laboratories activation input records a held-animal assertion; it does not implement or verify a physical pickup interaction."
            ]);

    /// <summary>Draws one outcome from the equal-probability categorical model.</summary>
    public static ShrinkRayOutcome SelectOutcome(uint seed)
    {
        ValidateSeed(seed);
        var state = NextState(seed);
        return (ShrinkRayOutcome)(state % 3u);
    }

    /// <summary>Runs one seeded trial from an explicit activation input with a held animal.</summary>
    public static ShrinkRayTrial RunTrial(uint seed, ShrinkRayActivationInput activation)
    {
        ArgumentNullException.ThrowIfNull(activation);
        return EvaluateForcedOutcome(SelectOutcome(seed), activation);
    }

    /// <summary>
    /// Compatibility path for callers that only have a preselected animal.
    /// This does not assert that the animal was physically held at activation.
    /// </summary>
    public static ShrinkRayTrial RunTrial(uint seed, ShrinkRayAnimalSelection selectedAnimal)
    {
        ArgumentNullException.ThrowIfNull(selectedAnimal);
        return EvaluateForcedOutcome(SelectOutcome(seed), selectedAnimal);
    }

    /// <summary>
    /// Deterministic seam for tests and authored demonstrations using an explicit held animal.
    /// It bypasses sampling without changing the probability model.
    /// </summary>
    public static ShrinkRayTrial EvaluateForcedOutcome(
        ShrinkRayOutcome outcome,
        ShrinkRayActivationInput activation)
    {
        ArgumentNullException.ThrowIfNull(activation);
        ValidateOutcome(outcome);
        return new ShrinkRayTrial(outcome, activation.HeldAnimal.Id, activation.HeldAnimal.DisplayName, true);
    }

    /// <summary>
    /// Compatibility seam for callers that have a selection but cannot assert held state.
    /// </summary>
    public static ShrinkRayTrial EvaluateForcedOutcome(
        ShrinkRayOutcome outcome,
        ShrinkRayAnimalSelection selectedAnimal)
    {
        ArgumentNullException.ThrowIfNull(selectedAnimal);
        ValidateOutcome(outcome);
        return new ShrinkRayTrial(outcome, selectedAnimal.Id, selectedAnimal.DisplayName, false);
    }

    /// <summary>Runs a reproducible batch and reports observed results separately from theory.</summary>
    public static ShrinkRayBatchResult RunBatch(
        uint seed,
        int sampleSize,
        ShrinkRayActivationInput activation)
    {
        ArgumentNullException.ThrowIfNull(activation);
        return RunBatchCore(seed, sampleSize, activation.HeldAnimal, animalWasHeldAtActivation: true);
    }

    /// <summary>Compatibility path for a preselected animal without held-state assertion.</summary>
    public static ShrinkRayBatchResult RunBatch(
        uint seed,
        int sampleSize,
        ShrinkRayAnimalSelection selectedAnimal)
    {
        ArgumentNullException.ThrowIfNull(selectedAnimal);
        return RunBatchCore(seed, sampleSize, selectedAnimal, animalWasHeldAtActivation: false);
    }

    private static ShrinkRayBatchResult RunBatchCore(
        uint seed,
        int sampleSize,
        ShrinkRayAnimalSelection selectedAnimal,
        bool animalWasHeldAtActivation)
    {
        ValidateSeed(seed);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleSize);

        var counts = new int[3];
        var state = seed;
        for (var i = 0; i < sampleSize; i++)
        {
            state = NextState(state);
            counts[(int)(state % 3u)]++;
        }

        return new ShrinkRayBatchResult(seed, sampleSize, selectedAnimal, counts, animalWasHeldAtActivation);
    }

    private static void ValidateOutcome(ShrinkRayOutcome outcome)
    {
        if (!Enum.IsDefined(outcome))
            throw new ArgumentOutOfRangeException(nameof(outcome));
    }

    private static void ValidateSeed(uint seed)
    {
        if (seed == 0)
            throw new ArgumentOutOfRangeException(nameof(seed), "The xorshift32 seed must be non-zero.");
    }

    // Xorshift32 is a permutation of all non-zero 32-bit states. Its period is
    // uint.MaxValue, which is divisible by three; mapping state % 3 is therefore
    // exactly balanced over a complete period (not merely approximately balanced).
    private static uint NextState(uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return state;
    }
}

/// <summary>The immutable animal identity asserted to be in the player's hands at activation.</summary>
public sealed record ShrinkRayActivationInput
{
    public ShrinkRayActivationInput(ShrinkRayAnimalSelection heldAnimal)
    {
        ArgumentNullException.ThrowIfNull(heldAnimal);
        HeldAnimal = heldAnimal;
    }

    public ShrinkRayAnimalSelection HeldAnimal { get; }
}

/// <summary>The mutually exclusive and exhaustive outcomes of the fictional incident.</summary>
public enum ShrinkRayOutcome : byte
{
    /// <summary>The intended animal target shrinks; the investigator remains normal-sized.</summary>
    TargetShrinks = 0,
    /// <summary>The ray backfires and reduces the investigator to ant scale.</summary>
    PlayerShrinks = 1,
    /// <summary>The investigator enlarges and fuses with the animal held at activation.</summary>
    PlayerAnimalFusion = 2
}

/// <summary>An animal chosen by the investigator before the apparatus is activated.</summary>
public sealed record ShrinkRayAnimalSelection
{
    public ShrinkRayAnimalSelection(string id, string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        Id = id.Trim();
        DisplayName = displayName.Trim();
    }

    public string Id { get; }
    public string DisplayName { get; }
}

/// <summary>One evaluated fictional incident outcome and its pre-activation animal input.</summary>
public sealed record ShrinkRayTrial
{
    public ShrinkRayTrial(
        ShrinkRayOutcome outcome,
        string selectedAnimalId,
        string selectedAnimalDisplayName,
        bool animalWasHeldAtActivation = false)
    {
        if (!Enum.IsDefined(outcome))
            throw new ArgumentOutOfRangeException(nameof(outcome));
        ArgumentException.ThrowIfNullOrWhiteSpace(selectedAnimalId);
        ArgumentException.ThrowIfNullOrWhiteSpace(selectedAnimalDisplayName);
        Outcome = outcome;
        SelectedAnimalId = selectedAnimalId.Trim();
        SelectedAnimalDisplayName = selectedAnimalDisplayName.Trim();
        AnimalWasHeldAtActivation = animalWasHeldAtActivation;
    }

    public ShrinkRayOutcome Outcome { get; }
    public string SelectedAnimalId { get; }
    public string SelectedAnimalDisplayName { get; }

    /// <summary>
    /// True only when the caller used the explicit activation-input contract.
    /// This is caller-supplied provenance, not physical pickup verification.
    /// </summary>
    public bool AnimalWasHeldAtActivation { get; }
}

/// <summary>
/// Immutable batch report. Counts and empirical proportions are observations from this
/// seeded sample; they are not evidence about real physical or biological probabilities.
/// </summary>
public sealed class ShrinkRayBatchResult
{
    internal ShrinkRayBatchResult(
        uint seed,
        int sampleSize,
        ShrinkRayAnimalSelection selectedAnimal,
        IReadOnlyList<int> counts,
        bool animalWasHeldAtActivation = false)
    {
        Seed = seed;
        SampleSize = sampleSize;
        SelectedAnimalId = selectedAnimal.Id;
        SelectedAnimalDisplayName = selectedAnimal.DisplayName;
        AnimalWasHeldAtActivation = animalWasHeldAtActivation;
        OutcomeCounts = Array.AsReadOnly(counts.ToArray());
        EmpiricalProportions = Array.AsReadOnly(counts.Select(x => (double)x / sampleSize).ToArray());
        AbsoluteDeviations = Array.AsReadOnly(
            EmpiricalProportions.Select(x => Math.Abs(x - 1d / 3d)).ToArray());
    }

    public uint Seed { get; }
    public int SampleSize { get; }
    public string SelectedAnimalId { get; }
    public string SelectedAnimalDisplayName { get; }

    /// <summary>Caller-supplied held-at-activation provenance; not physical pickup verification.</summary>
    public bool AnimalWasHeldAtActivation { get; }

    public IReadOnlyList<int> OutcomeCounts { get; }
    public IReadOnlyList<double> EmpiricalProportions { get; }
    public IReadOnlyList<double> AbsoluteDeviations { get; }
    public int TheoreticalProbabilityNumerator => ShrinkRayExperiment.TheoreticalProbabilityNumerator;
    public int TheoreticalProbabilityDenominator => ShrinkRayExperiment.TheoreticalProbabilityDenominator;
}

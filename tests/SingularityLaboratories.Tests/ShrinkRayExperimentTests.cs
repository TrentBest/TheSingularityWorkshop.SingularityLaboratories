using NUnit.Framework;
using TheSingularityWorkshop.SingularityLaboratories.Experiments;

namespace TheSingularityWorkshop.SingularityLaboratories.Tests;

[TestFixture]
public sealed class ShrinkRayExperimentTests
{
    private static ShrinkRayAnimalSelection Animal() => new("red-panda-01", "Red panda");
    private static ShrinkRayActivationInput Activation() => new(Animal());

    [TestCase(ShrinkRayOutcome.TargetShrinks)]
    [TestCase(ShrinkRayOutcome.PlayerShrinks)]
    [TestCase(ShrinkRayOutcome.PlayerAnimalFusion)]
    public void ForcedOutcome_ExercisesEveryCategoryAndPreservesSelectedAnimal(ShrinkRayOutcome outcome)
    {
        var trial = ShrinkRayExperiment.EvaluateForcedOutcome(outcome, Animal());

        Assert.That(trial.Outcome, Is.EqualTo(outcome));
        Assert.That(trial.SelectedAnimalId, Is.EqualTo("red-panda-01"));
        Assert.That(trial.SelectedAnimalDisplayName, Is.EqualTo("Red panda"));
        Assert.That(trial.AnimalWasHeldAtActivation, Is.False);
    }

    [TestCase(ShrinkRayOutcome.TargetShrinks)]
    [TestCase(ShrinkRayOutcome.PlayerShrinks)]
    [TestCase(ShrinkRayOutcome.PlayerAnimalFusion)]
    public void HeldActivation_ExercisesEveryCategoryAndPreservesExactHeldIdentity(ShrinkRayOutcome outcome)
    {
        var activation = Activation();
        var trial = ShrinkRayExperiment.EvaluateForcedOutcome(outcome, activation);

        Assert.That(trial.Outcome, Is.EqualTo(outcome));
        Assert.That(trial.SelectedAnimalId, Is.EqualTo(activation.HeldAnimal.Id));
        Assert.That(trial.SelectedAnimalDisplayName, Is.EqualTo(activation.HeldAnimal.DisplayName));
        Assert.That(trial.AnimalWasHeldAtActivation, Is.True);
    }

    [Test]
    public void SeededHeldActivation_PreservesHeldIdentityAndActivationProvenance()
    {
        var trial = ShrinkRayExperiment.RunTrial(20261217, Activation());

        Assert.That(trial.SelectedAnimalId, Is.EqualTo("red-panda-01"));
        Assert.That(trial.SelectedAnimalDisplayName, Is.EqualTo("Red panda"));
        Assert.That(trial.AnimalWasHeldAtActivation, Is.True);
        Assert.That(Enum.IsDefined(trial.Outcome), Is.True);
    }

    [Test]
    public void Definition_UsesConceptDemonstrationAndDisclosesFictionalLimits()
    {
        var definition = ShrinkRayExperiment.CreateDefinition();

        Assert.That(definition.Id, Is.EqualTo(ShrinkRayExperiment.ExperimentId));
        Assert.That(definition.Version, Is.EqualTo(ShrinkRayExperiment.ExperimentVersion));
        Assert.That(definition.ValidationLevel, Is.EqualTo(
            TheSingularityWorkshop.SingularityLaboratories.Contracts.ScientificValidationLevel.ConceptDemonstration));
        Assert.That(definition.Assumptions, Has.Count.GreaterThanOrEqualTo(3));
        Assert.That(definition.Limitations, Has.Count.GreaterThanOrEqualTo(4));
        Assert.That(definition.Limitations, Has.Some.Contains("fictional"));
        Assert.That(definition.Limitations, Has.Some.Contains("not empirical"));
        Assert.That(definition.Limitations, Has.Some.Contains("physical pickup"));
    }

    [Test]
    public void Model_DeclaresExactEqualRationalProbabilities()
    {
        Assert.That(ShrinkRayExperiment.TheoreticalProbabilityNumerator, Is.EqualTo(1));
        Assert.That(ShrinkRayExperiment.TheoreticalProbabilityDenominator, Is.EqualTo(3));
        Assert.That(Enum.GetValues<ShrinkRayOutcome>(), Has.Length.EqualTo(3));
    }

    [Test]
    public void SeededTrial_PreservesTheAnimalChosenBeforeActivation()
    {
        var trial = ShrinkRayExperiment.RunTrial(20261217, Animal());

        Assert.That(trial.SelectedAnimalId, Is.EqualTo("red-panda-01"));
        Assert.That(trial.SelectedAnimalDisplayName, Is.EqualTo("Red panda"));
        Assert.That(trial.AnimalWasHeldAtActivation, Is.False);
        Assert.That(Enum.IsDefined(trial.Outcome), Is.True);
    }

    [Test]
    public void Selection_IsDeterministicForTheSameSeed()
    {
        const uint seed = 20261217;

        Assert.That(
            ShrinkRayExperiment.SelectOutcome(seed),
            Is.EqualTo(ShrinkRayExperiment.SelectOutcome(seed)));
    }

    [Test]
    public void Batch_IsDeterministicAndReportsProvenanceAndEmpiricalDeviations()
    {
        var first = ShrinkRayExperiment.RunBatch(20261217, 100_000, Animal());
        var replay = ShrinkRayExperiment.RunBatch(20261217, 100_000, Animal());

        Assert.That(first.Seed, Is.EqualTo(20261217));
        Assert.That(first.SampleSize, Is.EqualTo(100_000));
        Assert.That(first.OutcomeCounts, Is.EqualTo(replay.OutcomeCounts));
        Assert.That(first.EmpiricalProportions, Is.EqualTo(replay.EmpiricalProportions));
        Assert.That(first.OutcomeCounts.Sum(), Is.EqualTo(first.SampleSize));
        Assert.That(first.OutcomeCounts, Has.Count.EqualTo(3));
        Assert.That(first.EmpiricalProportions, Has.Count.EqualTo(3));
        Assert.That(first.AbsoluteDeviations, Has.Count.EqualTo(3));
        Assert.That(first.SelectedAnimalId, Is.EqualTo("red-panda-01"));
        Assert.That(first.TheoreticalProbabilityNumerator, Is.EqualTo(1));
        Assert.That(first.TheoreticalProbabilityDenominator, Is.EqualTo(3));

        foreach (var proportion in first.EmpiricalProportions)
            Assert.That(proportion, Is.EqualTo(1d / 3d).Within(0.01));
    }

    [Test]
    public void HeldActivationBatch_PreservesHeldIdentityAndActivationProvenance()
    {
        var activation = Activation();
        var first = ShrinkRayExperiment.RunBatch(20261217, 10_000, activation);
        var replay = ShrinkRayExperiment.RunBatch(20261217, 10_000, activation);

        Assert.That(first.Seed, Is.EqualTo(20261217));
        Assert.That(first.SampleSize, Is.EqualTo(10_000));
        Assert.That(first.OutcomeCounts, Is.EqualTo(replay.OutcomeCounts));
        Assert.That(first.SelectedAnimalId, Is.EqualTo(activation.HeldAnimal.Id));
        Assert.That(first.SelectedAnimalDisplayName, Is.EqualTo(activation.HeldAnimal.DisplayName));
        Assert.That(first.AnimalWasHeldAtActivation, Is.True);
        Assert.That(replay.AnimalWasHeldAtActivation, Is.True);
    }

    [Test]
    public void SelectionOnlyBatch_DoesNotClaimHeldActivation()
    {
        var result = ShrinkRayExperiment.RunBatch(20261217, 100, Animal());
        Assert.That(result.AnimalWasHeldAtActivation, Is.False);
    }

    [Test]
    public void InvalidSeedAndSampleSizeAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ShrinkRayExperiment.SelectOutcome(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ShrinkRayExperiment.RunBatch(0, 10, Animal()));
        Assert.Throws<ArgumentOutOfRangeException>(() => ShrinkRayExperiment.RunBatch(1, 0, Animal()));
    }

    [Test]
    public void ForcedOutcome_RejectsUndefinedCategory()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ShrinkRayExperiment.EvaluateForcedOutcome((ShrinkRayOutcome)99, Animal()));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ShrinkRayExperiment.EvaluateForcedOutcome((ShrinkRayOutcome)99, Activation()));
    }
}

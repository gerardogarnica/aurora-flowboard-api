using System.Globalization;

namespace Aurora.Flowboard.Application.UnitTests.WorkItems;

public sealed class CreateWorkItemValidatorTests
{
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly CreateWorkItemValidator _validator;

    public CreateWorkItemValidatorTests()
    {
        _dateTimeProvider = Substitute.For<IDateTimeProvider>();
        _dateTimeProvider.Today.Returns(WorkItemCommandData.Today);
        _validator = new CreateWorkItemValidator(_dateTimeProvider);
    }

    [Fact]
    public void Should_Pass_When_CommandIsValid()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            "A valid description",
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            5,
            WorkItemCommandData.EstimatedCompletionDate);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_TitleIsEmpty()
    {
        CreateWorkItemCommand command = new(
            string.Empty,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Fail_When_TitleExceedsMaxLength()
    {
        string longTitle = new('A', WorkItem.MaxTitleLength + 1);
        CreateWorkItemCommand command = new(
            longTitle,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Fail_When_DescriptionExceedsMaxLength()
    {
        string longDescription = new('A', WorkItem.MaxDescriptionLength + 1);
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            longDescription,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_DescriptionIsNull()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_ProjectIdIsEmpty()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.Empty,
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Fail_When_EstimatedPointsIsZero()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            0,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_EstimatedPointsIsPositive()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            5,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_EstimatedCompletionDateIsInThePast()
    {
        DateOnly pastDate = WorkItemCommandData.Today.AddDays(-1);
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            pastDate);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_EstimatedCompletionDateIsToday()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            WorkItemCommandData.Today);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Pass_When_AssigneeIdIsNotProvided()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Pass_When_MilestoneIdIsNotProvided()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null,
            MilestoneId: null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_MilestoneIdIsEmpty()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null,
            MilestoneId: Guid.Empty);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_ComponentIdIsNotProvided()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null,
            ComponentId: null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_ComponentIdIsEmpty()
    {
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            null,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null,
            ComponentId: Guid.Empty);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Pass_When_DescriptionHasMaxLength()
    {
        string description = new('A', WorkItem.MaxDescriptionLength);
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            description,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_IncludeMaxLengthInMessage_When_DescriptionExceedsMaxLength()
    {
        string longDescription = new('A', WorkItem.MaxDescriptionLength + 1);
        CreateWorkItemCommand command = new(
            WorkItemCommandData.Title,
            longDescription,
            WorkItemType.Story,
            Priority.Medium,
            Guid.NewGuid(),
            null,
            null);

        var result = _validator.Validate(command);

        result.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Contain(WorkItem.MaxDescriptionLength.ToString(CultureInfo.InvariantCulture));
    }
}

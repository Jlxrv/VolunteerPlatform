using Domain.VolunteerPlatform.Domain.Enums;
using Domain.VolunteerPlatform.DomainEntities.User;
using Domain.ValueObjects;

namespace Domain.VolunteerPlatform.DomainEntities;

public class VolunteerProject
{
    private readonly ICollection<Application> _applications = [];
    private readonly ICollection<Rewiew> _rewiews = [];

    public Guid Id { get; } = Guid.NewGuid();

    public ProjectOrganizer Organizer { get; }

    public ProjectTitle Title { get; private set; }

    public ProjectDescription Description { get; private set; }

    public Location Location { get; private set; }

    public DateTime StartsAt { get; private set; }

    public DateTime EndsAt { get; private set; }

    public int RequiredVolunteers { get; private set; }

    public VolunteerProjectStatus Status { get; private set; } = VolunteerProjectStatus.Open;

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public IReadOnlyCollection<Application> Applications => _applications.ToList().AsReadOnly();

    public IReadOnlyCollection<Rewiew> Rewiews => _rewiews.ToList().AsReadOnly();

    public int ApprovedVolunteersCount => _applications.Count(x => x.Status == ApplicationStatus.Approved);

    public bool IsOpenForApplications =>
        Status == VolunteerProjectStatus.Open &&
        DateTime.UtcNow <= EndsAt &&
        ApprovedVolunteersCount < RequiredVolunteers;

    public VolunteerProject(
        ProjectOrganizer organizer,
        ProjectTitle title,
        ProjectDescription description,
        Location location,
        DateTime startsAt,
        DateTime endsAt,
        int requiredVolunteers)
    {
        Organizer = organizer ?? throw new ArgumentNullException(nameof(organizer));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Location = location ?? throw new ArgumentNullException(nameof(location));

        if (requiredVolunteers <= 0)
            throw new ArgumentOutOfRangeException(nameof(requiredVolunteers), requiredVolunteers, "Required volunteers must be positive.");

        if (endsAt <= startsAt)
            throw new ArgumentOutOfRangeException(nameof(endsAt), endsAt, "Project end date must be greater than start date.");

        StartsAt = startsAt;
        EndsAt = endsAt;
        RequiredVolunteers = requiredVolunteers;
    }

    public Application CreateApplication(Volunteer volunteer, ShortText motivation)
    {
        if (volunteer is null)
            throw new ArgumentNullException(nameof(volunteer));

        if (motivation is null)
            throw new ArgumentNullException(nameof(motivation));

        if (!IsOpenForApplications)
            throw new InvalidOperationException("Project is not open for applications.");

        if (_applications.Any(x =>
                x.Volunteer.Id == volunteer.Id &&
                x.Status != ApplicationStatus.Rejected &&
                x.Status != ApplicationStatus.Withdrawn))
        {
            throw new InvalidOperationException("Volunteer already has an active application for this project.");
        }

        var application = new Application(volunteer, this, motivation);
        _applications.Add(application);
        volunteer.RegisterApplication(application);
        return application;
    }

    public void ApproveApplication(Application application)
    {
        EnsureApplicationBelongsToProject(application);
        EnsureProjectIsNotClosed();

        if (ApprovedVolunteersCount >= RequiredVolunteers && application.Status == ApplicationStatus.Pending)
            throw new InvalidOperationException("Project volunteer limit has been reached.");

        application.Approve();
    }

    public void RejectApplication(Application application)
    {
        EnsureApplicationBelongsToProject(application);
        EnsureProjectIsNotClosed();

        application.Reject();
    }

    public Rewiew AddRewiew(Volunteer volunteer, ShortText text, int rating)
    {
        if (volunteer is null)
            throw new ArgumentNullException(nameof(volunteer));

        if (text is null)
            throw new ArgumentNullException(nameof(text));

        if (Status != VolunteerProjectStatus.Completed)
            throw new InvalidOperationException("Review can be added only after project completion.");

        if (!HasApprovedApplicationFor(volunteer))
            throw new InvalidOperationException("Volunteer does not have an approved application for this project.");

        if (_rewiews.Any(x => x.Volunteer.Id == volunteer.Id))
            throw new InvalidOperationException("This volunteer already has a review for this project.");

        var rewiew = new Rewiew(this, Organizer, volunteer, text, rating);
        _rewiews.Add(rewiew);
        volunteer.RegisterRewiew(rewiew);
        return rewiew;
    }

    public void StartProject()
    {
        if (Status != VolunteerProjectStatus.Open)
            throw new InvalidOperationException("Only an open project can be started.");

        Status = VolunteerProjectStatus.InProgress;
    }

    public void CompleteProject()
    {
        if (Status != VolunteerProjectStatus.InProgress)
            throw new InvalidOperationException("Only an in-progress project can be completed.");

        Status = VolunteerProjectStatus.Completed;
    }

    public void CancelProject()
    {
        if (Status == VolunteerProjectStatus.Completed)
            throw new InvalidOperationException("Completed project cannot be cancelled.");

        Status = VolunteerProjectStatus.Cancelled;
    }

    public bool HasApprovedApplicationFor(Volunteer volunteer)
        => volunteer is not null &&
           _applications.Any(x => x.Volunteer.Id == volunteer.Id && x.Status == ApplicationStatus.Approved);

    private void EnsureApplicationBelongsToProject(Application application)
    {
        if (application is null)
            throw new ArgumentNullException(nameof(application));

        if (application.Project.Id != Id)
            throw new InvalidOperationException("Application does not belong to this project.");
    }

    private void EnsureProjectIsNotClosed()
    {
        if (Status is VolunteerProjectStatus.Cancelled or VolunteerProjectStatus.Completed)
            throw new InvalidOperationException("Project is closed.");
    }

    public override string ToString()
        => $"{Id} {Title} {Status}";
}
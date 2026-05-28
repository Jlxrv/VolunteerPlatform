using Domain.VolunteerPlatform.Domain.Enums;
using Domain.VolunteerPlatform.DomainEntities.User;
using Domain.ValueObjects;

namespace Domain.VolunteerPlatform.DomainEntities;

public class Application
{
    public Guid Id { get; } = Guid.NewGuid();

    public Volunteer Volunteer { get; }

    public VolunteerProject Project { get; }

    public ShortText Motivation { get; }

    public DateTime AppliedAt { get; } = DateTime.UtcNow;

    public ApplicationStatus Status { get; private set; } = ApplicationStatus.Pending;

    public Application(Volunteer volunteer, VolunteerProject project, ShortText motivation)
    {
        Volunteer = volunteer ?? throw new ArgumentNullException(nameof(volunteer));
        Project = project ?? throw new ArgumentNullException(nameof(project));
        Motivation = motivation ?? throw new ArgumentNullException(nameof(motivation));
    }

    public void Approve()
    {
        if (Status != ApplicationStatus.Pending)
            throw new InvalidOperationException("Only a pending application can be approved.");

        Status = ApplicationStatus.Approved;
    }

    public void Reject()
    {
        if (Status != ApplicationStatus.Pending)
            throw new InvalidOperationException("Only a pending application can be rejected.");

        Status = ApplicationStatus.Rejected;
    }

    public void Withdraw()
    {
        if (Status is ApplicationStatus.Rejected or ApplicationStatus.Withdrawn)
            throw new InvalidOperationException("This application cannot be withdrawn.");

        if (Project.Status == VolunteerProjectStatus.Completed)
            throw new InvalidOperationException("Application for a completed project cannot be withdrawn.");

        Status = ApplicationStatus.Withdrawn;
    }

    public override string ToString()
        => $"{Id} {Volunteer.FullName} {Project.Title} {Status}";
}
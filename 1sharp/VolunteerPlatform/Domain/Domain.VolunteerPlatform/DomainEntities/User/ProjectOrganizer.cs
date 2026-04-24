using Domain.VolunteerPlatform.DomainEntities;
using Domain.ValueObjects;

namespace Domain.VolunteerPlatform.DomainEntities.User;

public class ProjectOrganizer
{
    private readonly ICollection<VolunteerProject> _projects = [];

    public Guid Id { get; } = Guid.NewGuid();

    public FullName FullName { get; private set; }

    public Email Email { get; private set; }

    public string OrganizationName { get; private set; }

    public DateTime RegisteredAt { get; } = DateTime.UtcNow;

    public IReadOnlyCollection<VolunteerProject> Projects => _projects.ToList().AsReadOnly();

    public ProjectOrganizer(FullName fullName, Email email, string organizationName)
    {
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        Email = email ?? throw new ArgumentNullException(nameof(email));

        if (string.IsNullOrWhiteSpace(organizationName))
            throw new ArgumentNullException(nameof(organizationName));

        if (organizationName.Length > 150)
            throw new ArgumentOutOfRangeException(nameof(organizationName), organizationName, "Organization name is too long.");

        OrganizationName = organizationName.Trim();
    }

    public VolunteerProject CreateProject(
        ProjectTitle title,
        ProjectDescription description,
        Location location,
        DateTime startsAt,
        DateTime endsAt,
        int requiredVolunteers)
    {
        var project = new VolunteerProject(this, title, description, location, startsAt, endsAt, requiredVolunteers);
        _projects.Add(project);
        return project;
    }

    public Application ApproveApplication(Application application)
    {
        if (application is null)
            throw new ArgumentNullException(nameof(application));

        if (application.Project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project of this application.");

        application.Project.ApproveApplication(application);
        return application;
    }

    public Application RejectApplication(Application application)
    {
        if (application is null)
            throw new ArgumentNullException(nameof(application));

        if (application.Project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project of this application.");

        application.Project.RejectApplication(application);
        return application;
    }

    public Rewiew LeaveRewiew(VolunteerProject project, Volunteer volunteer, ShortText text, int rating)
    {
        if (project is null)
            throw new ArgumentNullException(nameof(project));

        if (project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project.");

        return project.AddRewiew(volunteer, text, rating);
    }

    public void StartProject(VolunteerProject project)
    {
        if (project is null)
            throw new ArgumentNullException(nameof(project));

        if (project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project.");

        project.StartProject();
    }

    public void CompleteProject(VolunteerProject project)
    {
        if (project is null)
            throw new ArgumentNullException(nameof(project));

        if (project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project.");

        project.CompleteProject();
    }

    public void CancelProject(VolunteerProject project)
    {
        if (project is null)
            throw new ArgumentNullException(nameof(project));

        if (project.Organizer.Id != Id)
            throw new InvalidOperationException("This organizer does not own the project.");

        project.CancelProject();
    }

    internal void RegisterProject(VolunteerProject project)
    {
        _projects.Add(project);
    }

    public override string ToString()
        => $"{Id} {FullName} {OrganizationName}";
}

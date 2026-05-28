
using Domain.VolunteerPlatform.DomainEntities;
using Domain.ValueObjects;

namespace Domain.VolunteerPlatform.DomainEntities.User;

public class Volunteer
{
    private readonly ICollection<Application> _applications = [];
    private readonly ICollection<Rewiew> _rewiews = [];

    public Guid Id { get; } = Guid.NewGuid();

    public FullName FullName { get; private set; }

    public Email Email { get; private set; }

    public PhoneNumber PhoneNumber { get; private set; }

    public DateTime RegisteredAt { get; } = DateTime.UtcNow;

    public IReadOnlyCollection<Application> Applications => _applications.ToList().AsReadOnly();

    public IReadOnlyCollection<Rewiew> Rewiews => _rewiews.ToList().AsReadOnly();

    public Volunteer(FullName fullName, Email email, PhoneNumber phoneNumber)
    {
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullException(nameof(phoneNumber));
    }

    public Application ApplyForProject(VolunteerProject project, ShortText motivation)
    {
        if (project is null)
            throw new ArgumentNullException(nameof(project));

        if (motivation is null)
            throw new ArgumentNullException(nameof(motivation));

        return project.CreateApplication(this, motivation);
    }

    public void WithdrawApplication(Application application)
    {
        if (application is null)
            throw new ArgumentNullException(nameof(application));

        if (application.Volunteer.Id != Id)
            throw new InvalidOperationException("This application does not belong to this volunteer.");

        application.Withdraw();
    }

    internal void RegisterApplication(Application application)
    {
        _applications.Add(application);
    }

    internal void RegisterRewiew(Rewiew rewiew)
    {
        _rewiews.Add(rewiew);
    }

    public override string ToString()
        => $"{Id} {FullName} {Email}";
}
using Domain.VolunteerPlatform.Domain.Enums;
using Domain.VolunteerPlatform.DomainEntities.User;
using Domain.ValueObjects;

namespace Domain.VolunteerPlatform.DomainEntities;

public class Rewiew
{
    public Guid Id { get; } = Guid.NewGuid();

    public VolunteerProject Project { get; }

    public ProjectOrganizer Organizer { get; }

    public Volunteer Volunteer { get; }

    public ShortText Text { get; }

    public int Rating { get; }

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public Rewiew(VolunteerProject project, ProjectOrganizer organizer, Volunteer volunteer, ShortText text, int rating)
    {
        Project = project ?? throw new ArgumentNullException(nameof(project));
        Organizer = organizer ?? throw new ArgumentNullException(nameof(organizer));
        Volunteer = volunteer ?? throw new ArgumentNullException(nameof(volunteer));
        Text = text ?? throw new ArgumentNullException(nameof(text));

        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), rating, "Rating must be in range from 1 to 5.");

        if (project.Status != VolunteerProjectStatus.Completed)
            throw new InvalidOperationException("Review can be created only for completed projects.");

        if (!project.HasApprovedApplicationFor(volunteer))
            throw new InvalidOperationException("Volunteer does not have an approved application for this project.");

        if (project.Organizer.Id != organizer.Id)
            throw new InvalidOperationException("Review author must be the project organizer.");

        Rating = rating;
    }

    public override string ToString()
        => $"{Id} {Volunteer.FullName} {Rating}/5 {Text}";
}
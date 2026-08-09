using FargoSpaWellness.Models;

namespace FargoSpaWellness.Services;

public class AppState
{
    public List<SpaService> Services { get; set; } = new()
    {
        new SpaService
        {
            Id = 1,
            Name = "Swedish Massage",
            Description = "A relaxing full body massage that helps reduce stress and muscle tension.",
            Price = 85,
            Duration = 60,
            Category = "Massage"
        },
        new SpaService
        {
            Id = 2,
            Name = "Deep Tissue Massage",
            Description = "A deeper massage designed to target tight muscles and relieve tension.",
            Price = 95,
            Duration = 60,
            Category = "Massage"
        },
        new SpaService
        {
            Id = 3,
            Name = "Hot Stone Massage",
            Description = "A relaxing massage using heated stones to relax muscles and improve circulation.",
            Price = 110,
            Duration = 75,
            Category = "Massage"
        },
        new SpaService
        {
            Id = 4,
            Name = "Aromatherapy Massage",
            Description = "A calming massage using essential oils to promote relaxation and reduce stress.",
            Price = 100,
            Duration = 60,
            Category = "Massage"
        },
        new SpaService
        {
            Id = 5,
            Name = "Signature Facial",
            Description = "A complete facial treatment that cleanses, exfoliates and hydrates the skin.",
            Price = 80,
            Duration = 60,
            Category = "Facial"
        },
        new SpaService
        {
            Id = 6,
            Name = "Express Facial",
            Description = "A quick facial treatment for cleansing and hydration.",
            Price = 55,
            Duration = 30,
            Category = "Facial"
        },
        new SpaService
        {
            Id = 7,
            Name = "Body Scrub",
            Description = "A body treatment that removes dead skin cells and leaves skin smooth.",
            Price = 90,
            Duration = 60,
            Category = "Body"
        },
        new SpaService
        {
            Id = 8,
            Name = "Manicure",
            Description = "Nail shaping, cuticle care and polish application.",
            Price = 35,
            Duration = 45,
            Category = "Nails"
        },
        new SpaService
        {
            Id = 9,
            Name = "Pedicure",
            Description = "Foot care treatment including nail trimming, exfoliation and polish.",
            Price = 50,
            Duration = 60,
            Category = "Nails"
        },
        new SpaService
        {
            Id = 10,
            Name = "Waxing",
            Description = "Hair removal service available for different areas of the body.",
            Price = 20,
            Duration = 30,
            Category = "Waxing"
        }
    };

    public List<Appointment> Appointments { get; set; } = new();

    public List<Review> Reviews { get; set; } = new()
    {
        new Review
        {
            Id = 1,
            CustomerName = "Sarah",
            Rating = 5,
            Comment = "The massage was relaxing and the staff was very friendly."
        },
        new Review
        {
            Id = 2,
            CustomerName = "Emily",
            Rating = 5,
            Comment = "Beautiful atmosphere and excellent service."
        },
        new Review
        {
            Id = 3,
            CustomerName = "Jessica",
            Rating = 4,
            Comment = "The facial was great and my skin felt amazing afterward."
        }
    };

    public string CurrentUser { get; set; } = "";

    public void AddAppointment(Appointment appointment)
    {
        appointment.Id = Appointments.Count + 1;
        Appointments.Add(appointment);
    }

    public void CancelAppointment(int id)
    {
        var appointment = Appointments.FirstOrDefault(x => x.Id == id);

        if (appointment != null)
        {
            appointment.Status = "Cancelled";
        }
    }

    public void AddService(SpaService service)
    {
        service.Id = Services.Count + 1;
        Services.Add(service);
    }

    public void DeleteService(int id)
    {
        var service = Services.FirstOrDefault(x => x.Id == id);

        if (service != null)
        {
            Services.Remove(service);
        }
    }

    public void AddReview(Review review)
    {
        review.Id = Reviews.Count + 1;
        Reviews.Add(review);
    }
}
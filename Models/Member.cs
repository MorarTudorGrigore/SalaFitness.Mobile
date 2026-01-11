using System.ComponentModel.DataAnnotations;

namespace SalaFitness.Mobile.Models;

public class Member
{
    public int MemberId { get; set; }

    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    public int SubscriptionId { get; set; }
    public Subscription Subscription { get; set; }
}
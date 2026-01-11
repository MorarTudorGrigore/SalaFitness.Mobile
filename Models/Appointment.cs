namespace SalaFitness.Mobile.Models;

public class Appointment
{
    public int AppointmentId { get; set; }
    public DateTime Date { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; }
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; }
}
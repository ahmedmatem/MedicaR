using System;
using System.Collections.Generic;

namespace MedicaR.Data.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Speciality { get; set; } = null!;

    public string? Phone { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Examonation> Examonations { get; set; } = new List<Examonation>();

    public virtual User? User { get; set; }
}

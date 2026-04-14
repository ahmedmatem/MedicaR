using System;
using System.Collections.Generic;

namespace MedicaR.Data.Models;

public partial class Patient
{
    public int PatientId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Pin { get; set; } = null!;

    public string? Gender { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<Examonation> Examonations { get; set; } = new List<Examonation>();
}

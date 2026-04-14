using System;
using System.Collections.Generic;

namespace MedicaR.Data.Models;

public partial class Examonation
{
    public int ExaminationId { get; set; }

    public DateOnly ExaminationDate { get; set; }

    public string? Condition { get; set; }

    public string? Treatment { get; set; }

    public int? PatientId { get; set; }

    public int? DoctorId { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual Patient? Patient { get; set; }
}

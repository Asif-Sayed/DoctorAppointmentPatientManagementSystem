using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Prescription
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }

    public string MedicineDetails { get; set; } = null!;

    public string Advice { get; set; } = null!;

    public virtual Appointment Appointment { get; set; } = null!;
}

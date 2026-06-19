using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("Z_R_STAMPE2")]
public partial class Z_R_STAMPE2
{
    [Key]
    public int codice { get; set; }

    public string? descrizione { get; set; }

    public int? classe { get; set; }

    public string? nomerpt { get; set; }

    public string? DataSource { get; set; }

    public string? FORM { get; set; }

    public double? ExNumStm { get; set; }
}

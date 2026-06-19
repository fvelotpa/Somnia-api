using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_Temp_CONAI")]
public partial class Z_R_Temp_CONAI
{
    [StringLength(30)]
    [Unicode(false)]
    public string? Utente_Id { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    [StringLength(2)]
    public string? tipork { get; set; }

    [StringLength(1)]
    public string? serie { get; set; }

    public int? anno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? Stato { get; set; }

    [StringLength(15)]
    public string? controa { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? descart { get; set; }

    [StringLength(3)]
    public string? unmis { get; set; }

    public double? pesolordo { get; set; }

    public double? pesonetto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CER { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? descCER { get; set; }

    public double? qtafat { get; set; }

    public double? Valpesolordo { get; set; }

    public double? valpesonetto { get; set; }
}

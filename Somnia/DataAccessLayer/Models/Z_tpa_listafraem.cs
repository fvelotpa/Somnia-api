using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_tpa_listafraem")]
public partial class Z_tpa_listafraem
{
    [StringLength(255)]
    public string? Codice { get; set; }

    [StringLength(255)]
    public string? Descrizione { get; set; }

    [StringLength(255)]
    public string? Conto { get; set; }

    public double? Prezzo { get; set; }
}

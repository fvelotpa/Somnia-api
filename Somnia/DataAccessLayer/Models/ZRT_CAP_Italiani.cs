using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRT_CAP_Italiani")]
public partial class ZRT_CAP_Italiani
{
    [StringLength(255)]
    public string? Istat { get; set; }

    [StringLength(255)]
    public string? Comune { get; set; }

    [StringLength(255)]
    public string? Provincia { get; set; }

    [StringLength(255)]
    public string? Regione { get; set; }

    [StringLength(255)]
    public string? Prefisso { get; set; }

    [StringLength(255)]
    public string? CAP { get; set; }

    [StringLength(255)]
    public string? CodFisco { get; set; }

    public double? Abitanti { get; set; }
}

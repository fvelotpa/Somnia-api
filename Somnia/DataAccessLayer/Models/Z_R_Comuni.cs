using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_Comuni")]
public partial class Z_R_Comuni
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

    [StringLength(255)]
    public string? Abitanti { get; set; }

    [StringLength(255)]
    public string? Link { get; set; }
}

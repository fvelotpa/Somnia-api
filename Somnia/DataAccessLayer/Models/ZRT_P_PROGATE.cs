using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRT_P_PROGATE")]
public partial class ZRT_P_PROGATE
{
    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? CodSta { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? codProg { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? LottoBase { get; set; }
}

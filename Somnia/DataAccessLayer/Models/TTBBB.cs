using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pn_conto", "pn_annpar", "pn_numpar", "pn_alfpar", "pn_integr", "codditt")]
[Table("TTBBB")]
public partial class TTBBB
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int pn_conto { get; set; }

    [Key]
    public short pn_annpar { get; set; }

    [Key]
    public int pn_numpar { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string pn_alfpar { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pn_integr { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal pn_saldo { get; set; }
}

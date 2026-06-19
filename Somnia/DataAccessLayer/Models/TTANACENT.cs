using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "anc_conto", "anc_contoca", "anc_codcena", "anc_codcfam", "codditt")]
[Table("TTANACENT")]
public partial class TTANACENT
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int anc_conto { get; set; }

    /// <summary>
    /// conto ca
    /// </summary>
    [Key]
    public int anc_contoca { get; set; }

    [Key]
    public short anc_codcena { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string anc_codcfam { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal anc_perc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? anc_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? anc_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? anc_descfam { get; set; }
}

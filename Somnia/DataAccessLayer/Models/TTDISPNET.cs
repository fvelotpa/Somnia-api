using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "dn_codart", "dn_commeca", "dn_fase", "dn_lotto", "dn_tcindtagl", "codditt")]
[Table("TTDISPNET")]
public partial class TTDISPNET
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dn_codart { get; set; } = null!;

    [Key]
    public int dn_commeca { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_dispnet { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dn_unmis { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dn_confez2 { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? dn_unmis2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_qtacon2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_conver { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_qtaass { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? dn_descr { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short dn_fase { get; set; }

    /// <summary>
    /// (per ora non usato)
    /// </summary>
    [Key]
    public int dn_lotto { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string dn_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia del codart
    /// </summary>
    [Key]
    public short dn_tcindtagl { get; set; }
}

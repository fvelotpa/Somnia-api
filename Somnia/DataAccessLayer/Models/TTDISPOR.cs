using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codart", "tt_fase", "codditt")]
[Table("TTDISPOR")]
public partial class TTDISPOR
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
    public string tt_codart { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_esist { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_prenot { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scadord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scadimp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m1q1ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m1q1imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m1q2ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m1q2imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m2q1ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m2q1imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m2q2ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m2q2imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m3q1ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m3q1imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m3q2ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m3q2imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m4q1ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m4q1imp { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m4q2ord { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_m4q2imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vesist { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vprenot { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vscadord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vscadimp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm1q1ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm1q1imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm1q2ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm1q2imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm2q1ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm2q1imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm2q2ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm2q2imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm3q1ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm3q1imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm3q2ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm3q2imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm4q1ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm4q1imp { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm4q2ord { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_vm4q2imp { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    [Key]
    public short tt_fase { get; set; }
}

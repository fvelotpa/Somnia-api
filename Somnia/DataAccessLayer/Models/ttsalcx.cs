using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ttsalcx")]
public partial class ttsalcx
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int sa_progr { get; set; }

    public int instid { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_sotcon { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sa_descr { get; set; }

    [Column(TypeName = "money")]
    public decimal sa_saldo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? sa_dessez { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? sa_tipo { get; set; }

    public int sa_commeca { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string sa_codart { get; set; } = null!;

    public short sa_fase { get; set; }

    public int sa_codcena { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string sa_codcfam { get; set; } = null!;

    public int sa_conto { get; set; }

    public int sa_codstab { get; set; }

    public short sa_coddivi { get; set; }

    public int sa_codclie { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_saldoqta { get; set; }
}

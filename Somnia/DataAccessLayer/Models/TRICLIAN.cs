using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_CODICE", "codditt")]
[Table("TRICLIAN")]
public partial class TRICLIAN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string TI_CODICE { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal TI_IVADOV { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IVADED { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_CREDPREC { get; set; }

    [Column(TypeName = "money")]
    public decimal? TI_ACC12 { get; set; }

    [Column(TypeName = "money")]
    public decimal? TI_IVAVERS { get; set; }

    [Column(TypeName = "money")]
    public decimal? TI_SALDOANNO { get; set; }
}

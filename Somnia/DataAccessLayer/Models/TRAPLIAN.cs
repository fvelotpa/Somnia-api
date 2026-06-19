using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "TI_RK", "TI_CODTIPO", "codditt")]
[Table("TRAPLIAN")]
public partial class TRAPLIAN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string TI_RK { get; set; } = null!;

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string TI_CODTIPO { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string TI_DESTIPO { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal TI_IMPONIB { get; set; }

    [Column(TypeName = "money")]
    public decimal TI_IMPOSTA { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string TI_DESRK { get; set; } = null!;
}

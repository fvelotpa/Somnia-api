using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_riga")]
[Table("TTDETTMO")]
public partial class TTDETTMO
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_riga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_colli { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime tt_datcons { get; set; }
}

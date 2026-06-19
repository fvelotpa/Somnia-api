using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_conto", "codditt")]
[Table("TTSTPART")]
public partial class TTSTPART
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_conto { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_saldop { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_saldopval { get; set; }
}

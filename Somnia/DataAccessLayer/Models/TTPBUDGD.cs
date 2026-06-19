using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pbd_riga", "pbd_rigaa", "codditt")]
[Table("TTPBUDGD")]
public partial class TTPBUDGD
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbd_riga { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pbd_rigaa { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pbd_codart { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? pbd_desart { get; set; }

    public short? pbd_codlavo { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? pbd_deslavo { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pbd_unmis { get; set; }
}

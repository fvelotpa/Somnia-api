using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codcatc", "codditt")]
[Table("tabcatc")]
public partial class tabcatc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codcatc { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? tb_descatc { get; set; }

    public int tb_scagl1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scontc1 { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? tb_premio1 { get; set; }

    public int tb_scagl2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scontc2 { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? tb_premio2 { get; set; }

    public int tb_scagl3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scontc3 { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? tb_premio3 { get; set; }

    public int tb_scagl4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_scontc4 { get; set; }

    [StringLength(19)]
    [Unicode(false)]
    public string? tb_premio4 { get; set; }
}

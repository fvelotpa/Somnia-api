using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDTESCTR")]
[Table("ZRD_CQ_TesCTR")]
public partial class ZRD_CQ_TesCTR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDTESCTR { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    public int? CodCli { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CodArt { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescArt { get; set; }

    public int? IDMOD { get; set; }

    public int? AnnoOr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SeOr { get; set; }

    public int? NumOr { get; set; }

    public int? RigOr { get; set; }

    public double? Quant { get; set; }

    public int? Linea { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescLinea { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DaMatricola { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AMatricola { get; set; }

    public int? DaMatNum { get; set; }

    public int? AMatNum { get; set; }

    public int? IDOperatore { get; set; }

    public bool? Conforme { get; set; }

    [Unicode(false)]
    public string? NoteConfor { get; set; }

    public int? IDGrav { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }
}

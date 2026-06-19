using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "LI_CODIVA", "LI_CODATTI")]
[Table("LIQIVA")]
public partial class LIQIVA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short LI_CODIVA { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string LI_DESIVA { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal LI_ALIQ { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPONAC { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPOSAC { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPONVE { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPOSVE { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPONCO { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPOSCO { get; set; }

    [Key]
    public short LI_CODATTI { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPONACIND { get; set; }

    [Column(TypeName = "money")]
    public decimal LI_IMPOSACIND { get; set; }
}

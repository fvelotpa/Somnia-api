using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDDETTBOXPACK", "IDDETTDOC")]
[Table("ZRD_K_DETBOXPACK")]
public partial class ZRD_K_DETBOXPACK
{
    [Key]
    public int IDDETTBOXPACK { get; set; }

    [Key]
    public int IDDETTDOC { get; set; }

    public int? IDBOX { get; set; }

    public int? RIGA { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CODART { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DESCART { get; set; }

    public double? QTAART { get; set; }

    public double? PESOL { get; set; }

    public double? PESON { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? CUSTOMT { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SERDA { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SERA { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? DESCRSER { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? NOTA { get; set; }

    public int? IDTEST { get; set; }
}

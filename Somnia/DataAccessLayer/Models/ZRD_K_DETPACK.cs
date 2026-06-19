using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDDETTPACK", "IDDETTDOC")]
[Table("ZRD_K_DETPACK")]
public partial class ZRD_K_DETPACK
{
    [Key]
    public int IDDETTPACK { get; set; }

    [Key]
    public int IDDETTDOC { get; set; }

    public int? IDPALLET { get; set; }

    public double? QTAART { get; set; }

    public int? QTABOX { get; set; }

    public double? BOXDIMX { get; set; }

    public double? BOXDIMY { get; set; }

    public double? BOXDIMZ { get; set; }

    public double? BOXPESOL { get; set; }

    public double? BOXPESON { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? RIFBOX { get; set; }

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

    public int? NumPallet { get; set; }

    public double? Riga { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CodArt { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? DescArt { get; set; }

    public int? COLLI { get; set; }

    public int? IdBox { get; set; }

    public int? IDTEST { get; set; }
}

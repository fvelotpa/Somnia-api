using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDTEST", "CODDITT", "Anno", "NumDocPk")]
[Table("ZRD_K_TESTPACK")]
public partial class ZRD_K_TESTPACK
{
    [Key]
    public int IDTEST { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    public int? Conto { get; set; }

    [Key]
    public int Anno { get; set; }

    [Key]
    public int NumDocPk { get; set; }

    public DateOnly? DataDoc { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? riferim { get; set; }

    public int? TotBOX { get; set; }

    public int? TotPallet { get; set; }

    public double? TotPesoL { get; set; }

    public double? TotPesoN { get; set; }

    public double? TotVolume { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? TpDocRif { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Tipork { get; set; }

    public int? AnnoD { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? se { get; set; }

    public int? NumDoc { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? Intestatario { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? Destinazione { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? NotaPack { get; set; }
}

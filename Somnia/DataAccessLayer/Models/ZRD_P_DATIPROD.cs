using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDDATI", "CODDITT")]
[Table("ZRD_P_DATIPROD")]
public partial class ZRD_P_DATIPROD
{
    [Key]
    public int IDDATI { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DATA { get; set; }

    public int? LINEA { get; set; }

    public int? CAPOLINEA { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? TIPORK { get; set; }

    public short? ANNO { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SERIE { get; set; }

    public int? NUMDOC { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DESCORDINE { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CODART { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DESCART { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ORAINIZIO { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ORAFINE { get; set; }

    public int? DAMATRICOLA { get; set; }

    public int? AMATRICOLA { get; set; }

    public int? QTA { get; set; }

    public int? SCARTI { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? NOTESCARTI { get; set; }
}

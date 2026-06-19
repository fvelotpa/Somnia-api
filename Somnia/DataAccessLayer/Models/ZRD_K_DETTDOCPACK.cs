using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDDETTDOC", "IDTEST", "Anno", "NumDocPK")]
[Table("ZRD_K_DETTDOCPACK")]
public partial class ZRD_K_DETTDOCPACK
{
    [Key]
    public int IDDETTDOC { get; set; }

    [Key]
    public int IDTEST { get; set; }

    [Key]
    public int Anno { get; set; }

    [Key]
    public int NumDocPK { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? TipoDoc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Tipork { get; set; }

    public int? AnnoD { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Se { get; set; }

    public int? NumDoc { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CodArt { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Alias { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescArt { get; set; }

    public double? Qta { get; set; }

    public double? QtaBox { get; set; }

    public int? Conto { get; set; }

    public int? RigaD { get; set; }

    public double? QtaRes { get; set; }

    public double? QtaResBox { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Fl_BlocBOX { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? TipoOr { get; set; }

    public int? NumDor { get; set; }

    public int? NumOr { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? SeOr { get; set; }

    public int? AnnoOr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RifDocOr { get; set; }

    public int? Colore { get; set; }
}

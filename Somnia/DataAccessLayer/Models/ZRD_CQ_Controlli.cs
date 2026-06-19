using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDCTR", "IDCORCTR")]
[Table("ZRD_CQ_Controlli")]
public partial class ZRD_CQ_Controlli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDCTR { get; set; }

    [Key]
    public int IDCORCTR { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CTRPadre { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescPadre { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CTRFiglio { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? DescFiglio { get; set; }

    public bool? Fl_Ok { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? NoteCheck { get; set; }

    public double? Valore { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? NoteValore { get; set; }

    public double? RangeDaV { get; set; }

    public double? RangeAV { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Tipo { get; set; }
}

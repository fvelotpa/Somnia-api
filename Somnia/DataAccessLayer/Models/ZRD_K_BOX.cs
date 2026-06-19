using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDBOX", "IDTEST", "NUMBOX")]
[Table("ZRD_K_BOX")]
public partial class ZRD_K_BOX
{
    [Key]
    public int IDBOX { get; set; }

    [Key]
    public int IDTEST { get; set; }

    [Key]
    public int NUMBOX { get; set; }

    public double? QTAPERBOX { get; set; }

    public double? BDIMX { get; set; }

    public double? BDIMY { get; set; }

    public double? BDIMZ { get; set; }

    public double? BESOL { get; set; }

    public double? BESON { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? RIFBOX { get; set; }

    [StringLength(400)]
    [Unicode(false)]
    public string? NOTA { get; set; }

    public int? IDPallet { get; set; }

    public int? COLLI { get; set; }

    public int? Colore { get; set; }

    public int? NumPallet { get; set; }
}

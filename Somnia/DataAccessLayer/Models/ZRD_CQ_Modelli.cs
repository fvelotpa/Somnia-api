using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDMOD", "CodMod")]
[Table("ZRD_CQ_Modelli")]
public partial class ZRD_CQ_Modelli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDMOD { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string CodMod { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CTRPADRE { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Col_Img { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ModStm { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ModXls { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ModWord { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDT")]
[Table("ZRD_SM_TESTATA")]
public partial class ZRD_SM_TESTATum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DATA { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Note { get; set; }

    public int? FLDisp { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Stato { get; set; }

    public int? Liv { get; set; }
}

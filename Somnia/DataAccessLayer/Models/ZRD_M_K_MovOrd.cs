using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "IDT")]
[Table("ZRD_M_K_MovOrd")]
public partial class ZRD_M_K_MovOrd
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDT { get; set; }

    public int? CodID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codart { get; set; }

    public double? qta { get; set; }

    public int? codfor { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipork_or { get; set; }

    public int? anno_or { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? serie_or { get; set; }

    public int? numdoc_or { get; set; }

    public double? riga_or { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FlInv { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataInv { get; set; }
}

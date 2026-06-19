using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "fa_codcage", "codditt")]
[Table("TTSTFAG")]
public partial class TTSTFAG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short fa_codcage { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime fa_datfat { get; set; }

    [Column(TypeName = "money")]
    public decimal fa_totprov { get; set; }

    [Column(TypeName = "money")]
    public decimal fa_totiva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal fa_perciva { get; set; }

    [Column(TypeName = "money")]
    public decimal fa_enasag { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal fa_percenas { get; set; }

    [Column(TypeName = "money")]
    public decimal fa_ritenut { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal fa_percrit { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal fa_percritp { get; set; }

    [Column(TypeName = "money")]
    public decimal fa_bolli { get; set; }
}

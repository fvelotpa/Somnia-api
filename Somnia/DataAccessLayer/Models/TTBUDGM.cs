using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bum_riga", "bum_mese", "bum_escomp", "codditt")]
[Table("TTBUDGM")]
public partial class TTBUDGM
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_riga { get; set; }

    [Key]
    public short bum_mese { get; set; }

    [Key]
    public short bum_escomp { get; set; }

    [Column(TypeName = "money")]
    public decimal bum_valmesini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamesini { get; set; }

    [Column(TypeName = "money")]
    public decimal bum_valmesrev { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamesrev { get; set; }

    [Column(TypeName = "money")]
    public decimal bum_valmescon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal bum_qtamescon { get; set; }
}

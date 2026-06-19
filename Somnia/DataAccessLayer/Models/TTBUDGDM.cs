using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "budm_riga", "budm_rigaa", "budm_mese", "codditt")]
[Table("TTBUDGDM")]
public partial class TTBUDGDM
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_riga { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_rigaa { get; set; }

    [Key]
    public short budm_mese { get; set; }

    [Column(TypeName = "money")]
    public decimal budm_valmesini { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamesini { get; set; }

    [Column(TypeName = "money")]
    public decimal budm_valmesrev { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamesrev { get; set; }

    [Column(TypeName = "money")]
    public decimal budm_valmescon { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal budm_qtamescon { get; set; }
}

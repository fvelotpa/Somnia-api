using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codcvuo", "codditt")]
[Table("tabcvuo")]
public partial class tabcvuo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codcvuo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descvuo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_przvuo { get; set; }

    public short tb_codvuo2 { get; set; }
}

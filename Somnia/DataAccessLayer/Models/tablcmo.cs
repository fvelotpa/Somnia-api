using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codmodulo", "tb_codart", "codditt")]
[Table("tablcmo")]
public partial class tablcmo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tb_codart { get; set; } = null!;

    [Key]
    public short tb_codmodulo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_desmodulo { get; set; } = null!;

    public short tb_codarea { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? tb_codarticolic { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? tb_codarticocan { get; set; }
}

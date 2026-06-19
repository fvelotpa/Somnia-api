using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_tipoma", "tb_ntmacq", "tb_mcodiva", "codditt")]
[Table("TTTABPRVE")]
public partial class TTTABPRVE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoma { get; set; } = null!;

    [Key]
    public short tb_ntmacq { get; set; }

    [Key]
    public short tb_mcodiva { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_mimponib { get; set; }

    [Column(TypeName = "money")]
    public decimal tb_mimposta { get; set; }

    public short tb_mvcodiva { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desmcodiva { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tb_desmvcodiva { get; set; }
}

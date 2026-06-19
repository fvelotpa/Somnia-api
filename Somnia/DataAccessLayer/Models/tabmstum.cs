using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("tb_codmsta", "codditt")]
public partial class tabmstum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codmsta { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_desmsta { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_flstato { get; set; } = null!;
}
